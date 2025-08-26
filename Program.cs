Node[] routes = [
  new Node("foo", "lorem", [
    new Node("*", null, [
      new Node("bar", "ipsum", [])
    ])
  ])
];

Console.WriteLine(Search("/foo", routes));
Console.WriteLine(Search("/foo/hello", routes));
Console.WriteLine(Search("/foo/hello/bar", routes));

string? Search(string path, Node[] routes)
{
    return Search_(Tokenize(path), routes);
}

string? Search_(string[] tokens, Node[] routes)
{
    bool match = routes[0].Token == "*" || routes[0].Token == tokens[0];

    if (tokens.Length == 0 || routes.Length == 0)
    {
        return null;
    }
    else if (tokens.Length == 1)
    {
        return match ? routes[0].Response : null;
    }
    else
    {
        return match ? Search_(tokens[1..], routes[0].Children) : Search_(tokens, routes[1..]);
    }
}

string[] Tokenize(string path)
{
    return path.Split('/')[1..];
}

public record Node(string Token, string? Response, Node[] Children);
