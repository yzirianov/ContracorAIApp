namespace ContractorFinder.Services;

public class Localizer
{
    private readonly UserPreferencesService _prefs;

    public Localizer(UserPreferencesService prefs)
    {
        _prefs = prefs;
    }

    private bool IsFr => _prefs.Language == "fr";

    // Hero
    public string HeroTitle      => IsFr ? "Trouvez des entrepreneurs locaux" : "Find Local Contractors";
    public string HeroSubtitle   => IsFr ? "Recherchez des professionnels de confiance dans un rayon de 50 km" : "Search for trusted professionals within 50 km of your location";

    // Search form
    public string LabelPostal    => IsFr ? "Code postal" : "Postal / Zip Code";
    public string LabelType      => IsFr ? "Type d'entrepreneur" : "Contractor Type";
    public string BtnSearch      => IsFr ? "Rechercher" : "Search";

    // Results
    public string ResultsFound(int count, string postal) =>
        IsFr ? $"<strong>{count}</strong> entrepreneur{(count == 1 ? "" : "s")} trouvé{(count == 1 ? "" : "s")} près de <strong>{postal}</strong>"
             : $"<strong>{count}</strong> contractor{(count == 1 ? "" : "s")} found near <strong>{postal}</strong>";
    public string NoResults      => IsFr ? "Aucun entrepreneur trouvé dans un rayon de 50 km" : "No contractors found within 50 km";
    public string TryDifferent   => IsFr ? "Essayez un autre code postal ou sélectionnez « Tous les types »." : "Try a different postal code or select \"All Types\".";
    public string DistanceAway   => IsFr ? "de distance" : "away";
    public string EnterPostal    => IsFr ? "Entrez votre code postal ci-dessus pour trouver des entrepreneurs" : "Enter your postal code above to find contractors near you";

    // Errors
    public string ErrEnterPostal => IsFr ? "Veuillez entrer un code postal." : "Please enter a postal or zip code.";
    public string ErrNotFound(string p) => IsFr ? $"Impossible de trouver « {p} ». Vérifiez le code postal." : $"Could not find location for \"{p}\". Please check the postal code and try again.";

    // Navbar
    public string SignIn         => IsFr ? "Connexion" : "Sign in";
    public string Register       => IsFr ? "S'inscrire" : "Register";
    public string SignOut        => IsFr ? "Déconnexion" : "Sign out";

    // Profile
    public string ProfileTitle   => IsFr ? "Mon profil" : "My Profile";
    public string RecentSearches => IsFr ? "Recherches récentes" : "Recent Searches";
    public string NoSearches     => IsFr ? "Aucune recherche. " : "No searches yet. ";
    public string StartSearch    => IsFr ? "Commencez à chercher !" : "Start searching!";
    public string Results        => IsFr ? "résultats" : "results";

    // Settings
    public string SettingsTitle  => IsFr ? "Préférences" : "Preferences";
    public string ThemeLabel     => IsFr ? "Thème de couleur" : "Color Theme";
    public string LangLabel      => IsFr ? "Langue" : "Language";
    public string SaveBtn        => IsFr ? "Enregistrer" : "Save preferences";
    public string Saved          => IsFr ? "Enregistré !" : "Saved!";

    // Modal (contractor details)
    public string ModalGoogleLabel  => IsFr ? "Trouver cet entrepreneur sur Google" : "Find this contractor on Google";
    public string ModalViewReviews  => IsFr ? "Voir les avis" : "View Reviews";
    public string ModalOpenMaps     => IsFr ? "Ouvrir dans Maps" : "Open in Maps";

    // Footer
    public string FooterText     => IsFr ? "Trouvez des entrepreneurs locaux de confiance près de chez vous" : "Find trusted local contractors near you";

    // Reviews
    public string ReviewsTitle      => IsFr ? "Avis" : "Reviews";
    public string NoReviews         => IsFr ? "Aucun avis pour l'instant. Soyez le premier !" : "No reviews yet. Be the first!";
    public string YourReview        => IsFr ? "Votre avis" : "Your Review";
    public string ReviewComment     => IsFr ? "Commentaire (optionnel)" : "Comment (optional)";
    public string ReviewPlaceholder => IsFr ? "Partagez votre expérience..." : "Share your experience...";
    public string ReviewSubmit      => IsFr ? "Soumettre l'avis" : "Submit Review";
    public string ReviewSubmitted   => IsFr ? "Avis envoyé !" : "Review submitted!";
    public string ReviewUpdated     => IsFr ? "Avis mis à jour !" : "Review updated!";
    public string ReviewLoginPrompt => IsFr ? "Connectez-vous pour laisser un avis." : "Sign in to leave a review.";
    public string ReviewEditTitle   => IsFr ? "Modifier votre avis" : "Edit your review";
    public string ReviewsCount(int n) => IsFr ? $"{n} avis" : $"{n} review{(n == 1 ? "" : "s")}";

    // Theme names
    public string ThemeDefault   => IsFr ? "Défaut" : "Default";
    public string ThemeOcean     => IsFr ? "Océan" : "Ocean";
    public string ThemeForest    => IsFr ? "Forêt" : "Forest";
    public string ThemeSunset    => IsFr ? "Coucher de soleil" : "Sunset";
    public string ThemeDark      => IsFr ? "Sombre" : "Dark";

    // Contractor types
    public string TypeAllTypes   => IsFr ? "Tous les types" : "All Types";
    public string TranslateType(string type) => type switch
    {
        "All Types"          => TypeAllTypes,
        "Carpenter"          => IsFr ? "Charpentier" : "Carpenter",
        "Electrician"        => IsFr ? "Électricien" : "Electrician",
        "Flooring"           => IsFr ? "Revêtement de sol" : "Flooring",
        "General Contractor" => IsFr ? "Entrepreneur général" : "General Contractor",
        "HVAC"               => IsFr ? "Chauffage/Climatisation" : "HVAC",
        "Landscaper"         => IsFr ? "Paysagiste" : "Landscaper",
        "Masonry"            => IsFr ? "Maçonnerie" : "Masonry",
        "Painter"            => IsFr ? "Peintre" : "Painter",
        "Plumber"            => IsFr ? "Plombier" : "Plumber",
        "Roofer"             => IsFr ? "Couvreur" : "Roofer",
        _                    => type
    };

    // Date format
    public string FormatDate(DateTime dt) =>
        IsFr ? dt.ToString("d MMM, HH:mm", new System.Globalization.CultureInfo("fr-CA"))
             : dt.ToString("MMM d, h:mm tt", new System.Globalization.CultureInfo("en-CA"));

    // Auth pages
    public string LoginTitle     => IsFr ? "Bon retour" : "Welcome back";
    public string LoginSubtitle  => IsFr ? "Connectez-vous à votre compte ContractorFinder" : "Sign in to your ContractorFinder account";
    public string LoginEmail     => IsFr ? "Courriel" : "Email";
    public string LoginPassword  => IsFr ? "Mot de passe" : "Password";
    public string LoginBtn       => IsFr ? "Se connecter" : "Sign In";
    public string LoginNoAccount => IsFr ? "Pas de compte ? " : "Don't have an account? ";
    public string LoginCreate    => IsFr ? "Créez-en un" : "Create one";
    public string LoginError     => IsFr ? "Courriel ou mot de passe invalide. Réessayez." : "Invalid email or password. Please try again.";

    public string RegTitle       => IsFr ? "Créer un compte" : "Create account";
    public string RegSubtitle    => IsFr ? "Rejoignez ContractorFinder pour sauvegarder vos recherches" : "Join ContractorFinder to save your searches";
    public string RegDisplayName => IsFr ? "Nom affiché" : "Display Name";
    public string RegPassHint    => IsFr ? "(min. 6 caractères)" : "(min. 6 chars)";
    public string RegConfirm     => IsFr ? "Confirmer le mot de passe" : "Confirm Password";
    public string RegBtn         => IsFr ? "Créer un compte" : "Create Account";
    public string RegHasAccount  => IsFr ? "Déjà un compte ? " : "Already have an account? ";
    public string RegSignIn      => IsFr ? "Se connecter" : "Sign in";
}
