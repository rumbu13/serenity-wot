namespace Serenity.WebOfThings.Links;

public static class RelationshipExtensions
{
    extension(Thing td)
    {
        public Thing WithLink(
        string href,
        string? rel = null,
        string? type = null,
        string? sizes = null,
        IReadOnlyList<string>? hrefLang = null)
        {
            var links = td.Links is null ? [] : td.Links.ToList();
            links.Add(new Link
            {
                Href = href,
                Rel = rel,
                Type = type,
                Sizes = sizes,
                HrefLang = hrefLang
            });
            return td with { Links = links };
        }

        public Thing WithCollection(
            string href,
            string? type = "application/td+json") =>
            td.WithLink(href, rel: LinkRelations.Collection, type: type);

        public Thing WithItem(
            string href,
            string? type = "application/td+json") =>
            td.WithLink(href, rel: LinkRelations.Item, type: type);

        public Thing WithIcon(
            string href,
            string? type = null,
            string? sizes = null) =>
            td.WithLink(href, rel: LinkRelations.Icon, type: type, sizes: sizes);

        public Thing WithServiceDoc(
            string href,
            string? type = "text/html") =>
            td.WithLink(href, rel: LinkRelations.ServiceDoc, type: type);

        public IEnumerable<Link> LinksByRel(string rel) =>
            td.Links?.Where(l => string.Equals(l.Rel, rel, StringComparison.Ordinal)) ?? [];

        public IEnumerable<Uri> LinkedUris(string rel) =>
            td.LinksByRel(rel)
                .Select(l => Uri.TryCreate(l.Href, UriKind.RelativeOrAbsolute, out var uri) ? uri : null)
                .OfType<Uri>();
    }
}
