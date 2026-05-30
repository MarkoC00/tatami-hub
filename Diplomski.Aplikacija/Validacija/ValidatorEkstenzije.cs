using FluentValidation;

namespace Diplomski.Aplikacija.Validacija
{
    public static class ValidatorEkstenzije
    {
        private const string RegexVelikoSlovo = @"^[A-ZŠĐČĆŽ]";
        private const string RegexSamoSlova = @"^[A-Za-zŠĐČĆŽšđčćž\s\-]+$";

        public static IRuleBuilderOptions<T, string> PocinjeSVelikimslovom<T>(
            this IRuleBuilder<T, string> pravilo, string naziv)
            => pravilo.Matches(RegexVelikoSlovo)
                      .WithMessage($"{naziv} mora počinjati velikim slovom.");

        public static IRuleBuilderOptions<T, string> SamoSlova<T>(
            this IRuleBuilder<T, string> pravilo, string naziv)
            => pravilo.Matches(RegexSamoSlova)
                      .WithMessage($"{naziv} sme sadržati samo slova, razmake i crte.");
    }
}
