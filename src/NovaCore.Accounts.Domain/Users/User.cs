namespace NovaCore.Accounts.Domain.Users;

/// <summary>
/// Person-facing profile and preferences of one identity
/// </summary>
/// <remarks>
/// Holds no navigation or foreign key to other aggregates, so it can move to its own service.
/// </remarks>
public sealed class User : AggregateRoot<Guid>, IAuditable, ISoftDeleteEntity
{
    /// <summary>Sign-in name</summary>
    public string Username { get; private set; } = string.Empty;
    /// <summary>Name shown in the interface</summary>
    public string DisplayName { get; private set; } = string.Empty;
    /// <summary>Lifecycle state</summary>
    public UserStatus Status { get; private set; }
    /// <summary>Kind of user</summary>
    public UserType UserType { get; private set; }
    /// <summary>Whether the personal name was filled in</summary>
    public bool IsProfileCompleted { get; private set; }
    /// <summary>Last time the user was active</summary>
    public DateTime? LastSeenAt { get; private set; }
    /// <summary>Whether the user is removed from normal queries</summary>
    public bool IsDeleted { get; private set; }
    /// <summary>When the user was removed</summary>
    public DateTime? DeletedAt { get; private set; }
    /// <summary>Personal details</summary>
    public UserProfile? Profile { get; private set; }
    /// <summary>Picture</summary>
    public UserAvatar? Avatar { get; private set; }
    /// <summary>Ways to reach the user</summary>
    public ICollection<UserContact> Contacts { get; private set; } = [];
    /// <summary>Saved postal addresses</summary>
    public ICollection<UserAddress> Addresses { get; private set; } = [];
    /// <summary>Interface and locale preferences</summary>
    public UserSetting? Setting { get; private set; }
    /// <summary>Notification choices</summary>
    public UserNotificationSetting? NotificationSetting { get; private set; }
    /// <summary>Privacy choices</summary>
    public UserPrivacySetting? PrivacySetting { get; private set; }
    /// <summary>Requests to prove something about the user</summary>
    public ICollection<UserVerification> Verifications { get; private set; } = [];

    private User()
    {
    }

    /// <summary>
    /// Creates a user
    /// </summary>
    /// <param name="id">User id</param>
    /// <param name="username">Sign-in name</param>
    /// <param name="displayName">Name shown in the interface</param>
    /// <param name="userType">Kind of user</param>
    /// <param name="status">Initial state</param>
    /// <returns>The user</returns>
    public static User Create(
        Guid id,
        string username,
        string displayName,
        UserType userType,
        UserStatus status = UserStatus.PendingVerification)
    {
        Guard.NotEmpty(id, "User id");
        Guard.NotEmpty(username, "Username");

        return new User
        {
            Id = id,
            Username = username,
            DisplayName = displayName,
            UserType = userType,
            Status = status,
        };
    }

    // ============================================================================
    // Lifecycle
    // State changes of the user as a whole.
    // ============================================================================
    #region Lifecycle

    /// <summary>
    /// Changes the sign-in name and the shown name
    /// </summary>
    /// <param name="username">Sign-in name</param>
    /// <param name="displayName">Name shown in the interface</param>
    public void Rename(
        string username,
        string displayName)
    {
        Guard.NotEmpty(username, "Username");

        Username = username;
        DisplayName = displayName;
    }

    /// <summary>
    /// Changes the shown name
    /// </summary>
    /// <param name="displayName">Name shown in the interface</param>
    public void ChangeDisplayName(string displayName)
    {
        Guard.NotEmpty(displayName, "Display name");

        DisplayName = displayName.Trim();
    }

    /// <summary>
    /// Changes the kind of user
    /// </summary>
    /// <param name="userType">Kind of user</param>
    public void ChangeUserType(UserType userType) => UserType = userType;

    /// <summary>
    /// Records activity
    /// </summary>
    public void RecordLastSeen() => LastSeenAt = DateTime.UtcNow;

    /// <summary>
    /// Puts the user in good standing
    /// </summary>
    public void Activate() => Status = UserStatus.Active;

    /// <summary>
    /// Turns the user off
    /// </summary>
    public void Deactivate() => Status = UserStatus.Inactive;

    /// <summary>
    /// Blocks the user by administrator decision
    /// </summary>
    public void Suspend() => Status = UserStatus.Suspended;

    /// <summary>
    /// Blocks the user after failed sign-ins
    /// </summary>
    public void Lock() => Status = UserStatus.Locked;

    /// <summary>
    /// Removes the user from normal queries
    /// </summary>
    public void MarkDeleted()
    {
        if (IsDeleted) return;

        Status = UserStatus.Deleted;
        IsDeleted = true;
        DeletedAt = DateTime.UtcNow;
    }

    #endregion

    // ============================================================================
    // Profile and avatar
    // Personal details and picture.
    // ============================================================================
    #region Profile and avatar

    /// <summary>
    /// Creates or replaces the personal details
    /// </summary>
    /// <param name="personalName">Name of the person</param>
    /// <param name="birthday">Date of birth</param>
    /// <param name="gender">Gender</param>
    /// <param name="biography">Short self description</param>
    /// <param name="occupation">Job title</param>
    /// <param name="company">Employer</param>
    /// <param name="website">Personal website</param>
    /// <param name="language">Preferred language</param>
    /// <param name="timeZone">Time zone id</param>
    /// <param name="countryCode">Country code</param>
    public void UpdateProfile(
        PersonalName personalName,
        DateOnly? birthday = null,
        Gender gender = Gender.Unknown,
        string biography = "",
        string? occupation = null,
        string? company = null,
        string? website = null,
        LanguageCode? language = null,
        string? timeZone = null,
        string? countryCode = null)
    {
        Profile ??= UserProfile.Create(Id, personalName);
        Profile.Update(
            personalName,
            birthday,
            gender,
            biography,
            occupation,
            company,
            website,
            language,
            timeZone,
            countryCode);
        IsProfileCompleted = true;
    }

    /// <summary>
    /// Replaces the picture
    /// </summary>
    /// <param name="mediaId">Media of the picture</param>
    /// <param name="thumbnailMediaId">Media of the small version</param>
    /// <param name="displayMode">How the picture is fitted</param>
    public void SetAvatar(
        Guid mediaId,
        Guid? thumbnailMediaId = null,
        AvatarDisplayMode displayMode = AvatarDisplayMode.Original)
        => Avatar = UserAvatar.Create(
            Id,
            mediaId,
            thumbnailMediaId,
            displayMode,
            (Avatar?.Version ?? 0) + 1);

    /// <summary>
    /// Removes the picture
    /// </summary>
    public void RemoveAvatar() => Avatar = null;

    #endregion

    // ============================================================================
    // Contacts
    // One primary contact per channel.
    // ============================================================================
    #region Contacts

    /// <summary>
    /// Adds a contact
    /// </summary>
    /// <param name="contactType">Channel</param>
    /// <param name="value">Address or number</param>
    /// <param name="label">Free label</param>
    /// <param name="isPrimary">Is the main contact of its channel</param>
    /// <returns>The contact</returns>
    public UserContact AddContact(
        ContactType contactType,
        string value,
        string? label = null,
        bool isPrimary = false)
    {
        if (Contacts.Any(x => x.ContactType == contactType && x.Value == value))
            throw ExceptionFactory.Duplicate("This contact already exists.");

        if (isPrimary)
            ClearPrimary(contactType);

        var contact = UserContact.Create(
            Id,
            contactType,
            value,
            label,
            isPrimary);
        Contacts.Add(contact);

        return contact;
    }

    /// <summary>
    /// Sets the main contact of a channel, replacing the value of the current one
    /// </summary>
    /// <param name="contactType">Channel</param>
    /// <param name="value">Address or number</param>
    public void SetPrimaryValue(
        ContactType contactType,
        string value)
    {
        var current = Contacts.FirstOrDefault(x => x.ContactType == contactType && x.IsPrimary);
        if (current is null)
            AddContact(
                contactType,
                value,
                isPrimary: true);
        else if (current.Value != value)
            current.ChangeValue(value);
    }

    /// <summary>
    /// Removes a contact
    /// </summary>
    /// <param name="contactId">Contact id</param>
    public void RemoveContact(Guid contactId)
    {
        var contact = Contacts.FirstOrDefault(x => x.Id == contactId);
        if (contact is null) return;

        Contacts.Remove(contact);
    }

    /// <summary>
    /// Makes a contact the main one of its channel
    /// </summary>
    /// <param name="contactId">Contact id</param>
    public void SetPrimaryContact(Guid contactId)
    {
        var contact = FindContact(contactId);
        if (contact.IsPrimary) return;

        ClearPrimary(contact.ContactType);
        contact.SetPrimary(true);
    }

    /// <summary>
    /// Marks a contact as proven
    /// </summary>
    /// <param name="contactId">Contact id</param>
    public void VerifyContact(
        Guid contactId) => FindContact(contactId).Verify();

    /// <summary>
    /// Replaces the value of a contact and drops its proof
    /// </summary>
    /// <param name="contactId">Contact id</param>
    /// <param name="value">Address or number</param>
    public void ChangeContactValue(
        Guid contactId,
        string value)
        => FindContact(contactId).ChangeValue(value);

    /// <summary>
    /// Finds a contact or throws
    /// </summary>
    /// <param name="contactId">Contact id</param>
    /// <returns>The contact</returns>
    private UserContact FindContact(Guid contactId)
        => Contacts.FirstOrDefault(x => x.Id == contactId)
            ?? throw ExceptionFactory.EntityNotFound<UserContact>(contactId);

    /// <summary>
    /// Clears the primary flag of a channel
    /// </summary>
    /// <param name="contactType">Channel</param>
    private void ClearPrimary(ContactType contactType)
    {
        var primaryContacts = Contacts.Where(x => x.ContactType == contactType && x.IsPrimary);
        foreach (var contact in primaryContacts)
            contact.SetPrimary(false);
    }

    #endregion

    // ============================================================================
    // Addresses
    // One default address for deliveries and one for invoices.
    // ============================================================================
    #region Addresses

    /// <summary>
    /// Adds an address
    /// </summary>
    /// <param name="label">Name given by the user</param>
    /// <param name="receiver">Person who receives deliveries</param>
    /// <param name="address">Postal address</param>
    /// <param name="addressType">Purpose</param>
    /// <param name="isDefaultShipping">Is the default for deliveries</param>
    /// <param name="isDefaultBilling">Is the default for invoices</param>
    /// <returns>The address</returns>
    public UserAddress AddAddress(
        string label,
        Receiver receiver,
        Address address,
        AddressType addressType,
        bool isDefaultShipping = false,
        bool isDefaultBilling = false)
    {
        var userAddress = UserAddress.Create(
            Id,
            label,
            receiver,
            address,
            addressType);
        Addresses.Add(userAddress);

        if (isDefaultShipping)
            SetDefaultShippingAddress(userAddress.Id);

        if (isDefaultBilling)
            SetDefaultBillingAddress(userAddress.Id);

        return userAddress;
    }

    /// <summary>
    /// Replaces the content of an address
    /// </summary>
    /// <param name="addressId">Address id</param>
    /// <param name="label">Name given by the user</param>
    /// <param name="receiver">Person who receives deliveries</param>
    /// <param name="address">Postal address</param>
    /// <param name="addressType">Purpose</param>
    /// <param name="building">Building name</param>
    /// <param name="apartment">Apartment number</param>
    /// <param name="floor">Floor</param>
    /// <param name="deliveryInstruction">Note for the courier</param>
    /// <param name="geoLocation">Point on the map</param>
    public void UpdateAddress(
        Guid addressId,
        string label,
        Receiver receiver,
        Address address,
        AddressType addressType,
        string? building = null,
        string? apartment = null,
        string? floor = null,
        string? deliveryInstruction = null,
        GeoLocation? geoLocation = null)
        => FindAddress(addressId).Update(
            label,
            receiver,
            address,
            addressType,
            building,
            apartment,
            floor,
            deliveryInstruction,
            geoLocation);

    /// <summary>
    /// Removes an address
    /// </summary>
    /// <param name="addressId">Address id</param>
    public void RemoveAddress(Guid addressId)
    {
        var address = Addresses.FirstOrDefault(x => x.Id == addressId);
        if (address is null) return;

        Addresses.Remove(address);
    }

    /// <summary>
    /// Makes an address the default for deliveries
    /// </summary>
    /// <param name="addressId">Address id</param>
    public void SetDefaultShippingAddress(Guid addressId)
    {
        var target = FindAddress(addressId);

        foreach (var address in Addresses)
            address.SetDefaultShipping(address == target);
    }

    /// <summary>
    /// Makes an address the default for invoices
    /// </summary>
    /// <param name="addressId">Address id</param>
    public void SetDefaultBillingAddress(Guid addressId)
    {
        var target = FindAddress(addressId);

        foreach (var address in Addresses)
            address.SetDefaultBilling(address == target);
    }

    /// <summary>
    /// Finds an address or throws
    /// </summary>
    /// <param name="addressId">Address id</param>
    /// <returns>The address</returns>
    private UserAddress FindAddress(Guid addressId)
        => Addresses.FirstOrDefault(x => x.Id == addressId)
            ?? throw ExceptionFactory.EntityNotFound<UserAddress>(addressId);

    #endregion

    // ============================================================================
    // Settings
    // Interface, notification and privacy choices.
    // ============================================================================
    #region Settings

    /// <summary>
    /// Replaces the interface and locale preferences
    /// </summary>
    /// <param name="theme">Colour theme</param>
    /// <param name="language">Interface language</param>
    /// <param name="currency">Currency code</param>
    /// <param name="timeZone">Time zone id</param>
    /// <param name="dateFormat">Date pattern</param>
    /// <param name="timeFormat">Clock style</param>
    /// <param name="firstDayOfWeek">First day of the week</param>
    /// <param name="dashboardLayout">Saved dashboard layout</param>
    /// <param name="sidebarCollapsed">Sidebar starts collapsed</param>
    /// <param name="itemsPerPage">Rows per page</param>
    public void UpdateSettings(
        ThemeMode theme = ThemeMode.System,
        LanguageCode? language = null,
        string? currency = null,
        string? timeZone = null,
        string? dateFormat = null,
        TimeFormat timeFormat = TimeFormat.TwentyFourHours,
        WeekDay firstDayOfWeek = WeekDay.Monday,
        string? dashboardLayout = null,
        bool sidebarCollapsed = false,
        int itemsPerPage = 20)
    {
        Setting ??= UserSetting.Create(Id);
        Setting.Update(
            theme,
            language,
            currency,
            timeZone,
            dateFormat,
            timeFormat,
            firstDayOfWeek,
            dashboardLayout,
            sidebarCollapsed,
            itemsPerPage);
    }

    /// <summary>
    /// Replaces the notification choices
    /// </summary>
    /// <param name="emailEnabled">Email channel</param>
    /// <param name="smsEnabled">SMS channel</param>
    /// <param name="pushEnabled">Push channel</param>
    /// <param name="realtimeEnabled">In-app realtime channel</param>
    /// <param name="marketingEnabled">Marketing topic</param>
    /// <param name="orderEnabled">Order topic</param>
    /// <param name="promotionEnabled">Promotion topic</param>
    /// <param name="securityEnabled">Security topic</param>
    public void UpdateNotificationSettings(
        bool emailEnabled = true,
        bool smsEnabled = false,
        bool pushEnabled = true,
        bool realtimeEnabled = true,
        bool marketingEnabled = false,
        bool orderEnabled = true,
        bool promotionEnabled = false,
        bool securityEnabled = true)
    {
        NotificationSetting ??= UserNotificationSetting.Create(Id);
        NotificationSetting.Update(
            emailEnabled,
            smsEnabled,
            pushEnabled,
            realtimeEnabled,
            marketingEnabled,
            orderEnabled,
            promotionEnabled,
            securityEnabled);
    }

    /// <summary>
    /// Replaces the privacy choices
    /// </summary>
    /// <param name="showBirthday">Show the birthday</param>
    /// <param name="showEmail">Show the email</param>
    /// <param name="showPhoneNumber">Show the phone number</param>
    /// <param name="allowTracking">Allow activity tracking</param>
    /// <param name="allowRecommendation">Allow recommendations</param>
    /// <param name="allowPersonalizedAds">Allow personalized ads</param>
    public void UpdatePrivacySettings(
        bool showBirthday = false,
        bool showEmail = false,
        bool showPhoneNumber = false,
        bool allowTracking = false,
        bool allowRecommendation = false,
        bool allowPersonalizedAds = false)
    {
        PrivacySetting ??= UserPrivacySetting.Create(Id);
        PrivacySetting.Update(
            showBirthday,
            showEmail,
            showPhoneNumber,
            allowTracking,
            allowRecommendation,
            allowPersonalizedAds);
    }

    #endregion

    // ============================================================================
    // Verifications
    // At most one pending request per type.
    // ============================================================================
    #region Verifications

    /// <summary>
    /// Opens a verification request
    /// </summary>
    /// <param name="verificationType">What is verified</param>
    /// <param name="note">Note</param>
    /// <returns>The request</returns>
    public UserVerification RequestVerification(
        VerificationType verificationType,
        string? note = null)
    {
        if (Verifications.Any(x => x.VerificationType == verificationType && x.VerificationStatus == VerificationStatus.Pending))
            throw ExceptionFactory.InvalidState("A verification of this type is already pending.");

        var verification = UserVerification.Request(
            Id,
            verificationType,
            note);
        Verifications.Add(verification);

        return verification;
    }

    /// <summary>
    /// Confirms a request
    /// </summary>
    /// <param name="verificationId">Verification id</param>
    public void CompleteVerification(
        Guid verificationId) => FindVerification(verificationId).Verify();

    /// <summary>
    /// Refuses a request
    /// </summary>
    /// <param name="verificationId">Verification id</param>
    /// <param name="note">Reason</param>
    public void RejectVerification(
        Guid verificationId,
        string? note = null)
        => FindVerification(verificationId).Reject(note);

    /// <summary>
    /// Marks a request as timed out
    /// </summary>
    /// <param name="verificationId">Verification id</param>
    public void ExpireVerification(
        Guid verificationId) => FindVerification(verificationId).Expire();

    /// <summary>
    /// Finds a request or throws
    /// </summary>
    /// <param name="verificationId">Verification id</param>
    /// <returns>The request</returns>
    private UserVerification FindVerification(Guid verificationId)
        => Verifications.FirstOrDefault(x => x.Id == verificationId)
            ?? throw ExceptionFactory.EntityNotFound<UserVerification>(verificationId);

    #endregion
}
