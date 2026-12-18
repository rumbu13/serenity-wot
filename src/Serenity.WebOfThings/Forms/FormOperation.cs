namespace Serenity.WebOfThings.Forms;

[Flags]
public enum FormOperation
{
    None = 0,
    ReadProperty = 1 << 0,
    WriteProperty = 1 << 1,
    ObserveProperty = 1 << 2,
    UnobserveProperty = 1 << 3,
    InvokeAction = 1 << 4,
    QueryAction = 1 << 5,
    CancelAction = 1 << 6,
    SubscribeEvent = 1 << 7,
    UnsubscribeEvent = 1 << 8,
    ReadAllProperties = 1 << 9,
    WriteAllProperties = 1 << 10,
    ObserveAllProperties = 1 << 11,
    UnobserveAllProperties = 1 << 12,
    ReadMultipleProperties = 1 << 13,
    WriteMultipleProperties = 1 << 14,
    QueryAllActions = 1 << 15,
    SubscribeAllEvents = 1 << 16,
    UnsubscribeAllEvents = 1 << 17
}
