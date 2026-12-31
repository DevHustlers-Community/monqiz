using HandlebarsDotNet;
using ServicesAbstraction.Interfaces.Email;
using System.Collections.Concurrent;

namespace Services.Implementation
{
    public class HandlebarsTemplateService : IEmailTemplateService
    {
        private readonly ConcurrentDictionary<string, HandlebarsTemplate<object, object>> _compiledTemplates = new(StringComparer.OrdinalIgnoreCase);

        public async Task<string> RenderAsync<TModel>(string templateName, TModel model)
        {
            var fileName = templateName.EndsWith(".hbs", StringComparison.OrdinalIgnoreCase)
                ? templateName
                : $"{templateName}.hbs";

            if (!_compiledTemplates.TryGetValue(fileName, out var compiledTemplate))
            {
                var path = Path.Combine(AppContext.BaseDirectory, "Email", "Templates", fileName);
                if (!File.Exists(path))
                    throw new FileNotFoundException($"Email template '{fileName}' was not found.", path);

                var template = await File.ReadAllTextAsync(path);
                compiledTemplate = Handlebars.Compile(template);
                _compiledTemplates.TryAdd(fileName, compiledTemplate);
            }

            return compiledTemplate(model!);
        }
    }
}