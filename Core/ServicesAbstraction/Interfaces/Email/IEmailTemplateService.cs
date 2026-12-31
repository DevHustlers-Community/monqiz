namespace ServicesAbstraction.Interfaces.Email
{
    public interface IEmailTemplateService
    {
        Task<string> RenderAsync<TModel>(string templateName, TModel model);
    }
}