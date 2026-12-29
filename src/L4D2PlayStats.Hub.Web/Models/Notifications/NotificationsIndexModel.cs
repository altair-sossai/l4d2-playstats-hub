using L4D2PlayStats.Hub.Core.Infrastructure.Models;

namespace L4D2PlayStats.Hub.Web.Models.Notifications;

public record NotificationsIndexModel(Page<NotificationView> Notifications, int Unread, TimeZoneInfo TimeZone);
