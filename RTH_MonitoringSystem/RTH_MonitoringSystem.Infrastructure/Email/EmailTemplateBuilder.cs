namespace RTH_MonitoringSystem.Infrastructure.Email
{
    public static class EmailTemplateBuilder
    {
        public static string BuildActionEmail(
        string fullName, string heading, string introText,
        string buttonText, string actionLink, string expiryNote)
        {
            return $@"
            <div style='font-family: Arial, sans-serif; max-width: 600px; margin: 0 auto;'>
                <h2 style='color: #4F46E5;'>{heading}, {fullName}</h2>
                <p>{introText}</p>
                <a href='{actionLink}' 
                   style='display: inline-block; padding: 12px 24px; background-color: #4F46E5; 
                          color: white; text-decoration: none; border-radius: 8px; margin: 16px 0;'>
                    {buttonText}
                </a>
                <p style='color: #666; font-size: 14px;'>{expiryNote}</p>
                <p style='color: #666; font-size: 14px;'>
                    Əgər bu tələbi siz göndərməmisinizsə, bu email-i nəzərə almayın.
                </p>
            </div>";
        }
    }
}
