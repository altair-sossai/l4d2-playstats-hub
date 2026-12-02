using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc;

namespace L4D2PlayStats.Hub.Web.Models.Api.V1.Servers;

/// <summary>
/// Where to start reading the feed of a server.
/// </summary>
public class FeedParameters
{
    /// <summary>Return only the items with a <c>sequence</c> greater than this one. 0, the default, returns every item the site still keeps. When the site restarted and the value is ahead of the feed, every item is returned again.</summary>
    /// <example>0</example>
    [FromQuery(Name = AppConsts.PublicApiAfterParameter)]
    [Range(0, long.MaxValue, ErrorMessage = AppConsts.PublicApiAfterMessage)]
    public long After { get; init; }
}
