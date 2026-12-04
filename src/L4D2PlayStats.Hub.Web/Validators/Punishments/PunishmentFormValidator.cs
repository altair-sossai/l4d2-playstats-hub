using FluentValidation;
using L4D2PlayStats.Hub.Web.Helpers;
using L4D2PlayStats.Hub.Web.Models.Punishments;
using L4D2PlayStats.Hub.Web.Validators.Extensions;

namespace L4D2PlayStats.Hub.Web.Validators.Punishments;

public class PunishmentFormValidator : AbstractValidator<PunishmentForm>
{
    public PunishmentFormValidator()
    {
        When(form => form.Id == null, () => RuleFor(form => form.CommunityId).AnySteamId());
        RuleFor(form => form.Points).NotNull().WithMessage(AppConsts.PunishmentPointsInvalidMessage).Range(1, Core.AppConsts.MaxScore, AppConsts.PunishmentPointsInvalidMessage);
        RuleFor(form => form.ReasonChoice).Must(PunishmentReasons.IsValid).WithMessage(AppConsts.PunishmentReasonRequiredMessage);
        When(form => !PunishmentReasons.IsPreset(form.ReasonChoice), () => RuleFor(form => form.Reason).Required(AppConsts.PunishmentReasonRequiredMessage).MaximumLength(Core.AppConsts.PunishmentReasonMaxLength).WithMessage(AppConsts.PunishmentReasonRequiredMessage));
        RuleFor(form => form.AppliesAt).Must(value => ChampionshipDates.ToUtc(value, TimeZoneInfo.Utc) != null).WithMessage(AppConsts.PunishmentDateInvalidMessage);
        RuleFor(form => form.MatchId).Must(id => id is null or > 0).WithMessage(AppConsts.PunishmentMatchInvalidMessage);
    }
}
