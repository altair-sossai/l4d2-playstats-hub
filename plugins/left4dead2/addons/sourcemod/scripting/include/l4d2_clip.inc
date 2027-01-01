#if defined _l4d2_clip_included_
    #endinput
#endif
#define _l4d2_clip_included_

/**
 * Sends to the site whom the broadcast was watching around a clip that was not asked with !clip.
 *
 * @param clip      Number of the clip on the site
 * @param moment    Moment of the clip, in engine time
 * @param before    Seconds before the moment
 * @param after     Seconds after the moment
 */
native void L4D2Clip_SendCamera(int clip, float moment, int before, int after);

public SharedPlugin __pl_l4d2_clip =
{
    name = "l4d2_clip",
    file = "l4d2_clip.smx",
#if defined REQUIRE_PLUGIN
    required = 1,
#else
    required = 0,
#endif
};

#if !defined REQUIRE_PLUGIN
public void __pl_l4d2_clip_SetNTVOptional()
{
    MarkNativeAsOptional("L4D2Clip_SendCamera");
}
#endif
