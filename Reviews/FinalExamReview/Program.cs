using System;

public class Program
{
    public static int Main()
    {
        int failures = 0;

        // A. Constructors and fields
        FoundItem defaultItem = new FoundItem();
        failures += Check("T01 Default item", defaultItem.ItemName == "Unknown item"
            && defaultItem.StorageLocation == "Front desk" && !defaultItem.IsClaimed);

        ClaimRequest draft = new ClaimRequest();
        failures += Check("T02 Draft without an item", draft.Item == null
            && !draft.CanApprove() && !draft.Approve() && !draft.IsApproved);

        FoundItem item = new FoundItem("Headphones", "Front desk", "J initials");
        ClaimRequest correctClaim = new ClaimRequest("Jordan", "J initials", item);
        failures += Check("T03 Parameterized constructors", item.ItemName == "Headphones"
            && item.StorageLocation == "Front desk" && !item.IsClaimed
            && correctClaim.ClaimantName == "Jordan"
            && correctClaim.ProvidedDetail == "J initials"
            && correctClaim.Item == item && !correctClaim.IsApproved);

        // B. Getters, setters, and validation
        item.ItemName = "Wireless headphones";
        failures += Check("T04 Read and update a property", item.ItemName == "Wireless headphones");

        item.StorageLocation = "Room 104";
        failures += Check("T05 Accept a valid location", item.StorageLocation == "Room 104");

        item.StorageLocation = "";
        failures += Check("T06 Reject a blank location", item.StorageLocation == "Room 104");

        // C. Methods with arguments and return values
        item.MoveTo("Cabinet 2");
        item.MoveTo(" ");
        failures += Check("T07 MoveTo uses the same validation", item.StorageLocation == "Cabinet 2");

        failures += Check("T08 Match an identifying detail", item.MatchesDetail("J initials")
            && !item.MatchesDetail("Blue case") && !defaultItem.MatchesDetail(""));

        // D. Three claims share the same FoundItem object.
        ClaimRequest wrongClaim = new ClaimRequest("Alex", "Blue case", item);
        bool wrongApproved = wrongClaim.Approve();
        failures += Check("T09 Reject the wrong detail", !wrongApproved
            && !wrongClaim.IsApproved && !item.IsClaimed);

        bool canApprove = correctClaim.CanApprove();
        bool correctApproved = correctClaim.Approve();
        failures += Check("T10 Approve the matching claim", canApprove && correctApproved
            && correctClaim.IsApproved && item.IsClaimed);

        ClaimRequest laterClaim = new ClaimRequest("Taylor", "J initials", item);
        bool laterApproved = laterClaim.Approve();
        failures += Check("T11 Reject a second claim for the same item", !laterApproved
            && !laterClaim.IsApproved && item.IsClaimed && correctClaim.IsApproved);

        string summary = correctClaim.GetClaimSummary();
        failures += Check("T12 Return a summary string",
            summary == "Claimant: Jordan, Item: Wireless headphones, Approved: True");

        Console.WriteLine();
        Console.WriteLine(item.GetItemSummary());
        Console.WriteLine(summary);
        Console.WriteLine($"Failures: {failures}");

        // E. Compiler practice. Uncomment one line, build, then restore the comment.

        // E01: The statement needs a semicolon.
        // Console.WriteLine(item.ItemName)

        // E02: The method call needs its closing parenthesis.
        // Console.WriteLine(item.ItemName;

        // E03: Main cannot access the private field. Use item.ItemName.
        // Console.WriteLine(item.itemName);

        // E04: ClaimRequest has zero- and three-argument constructors.
        // ClaimRequest missingArgument = new ClaimRequest("Jordan", "J initials");

        // E05: The second argument must be a string. The FoundItem goes third.
        // ClaimRequest wrongOrder = new ClaimRequest("Jordan", item, "J initials");

        // E06: A bool field needs true or false without quotation marks.
        // item.IsClaimed = "true";

        // E07: MoveTo returns void, so call it as its own statement.
        // bool moved = item.MoveTo("Room 104");

        // E08: A property is accessed without parentheses.
        // Console.WriteLine(item.StorageLocation());

        return failures;
    }

    private static int Check(string label, bool passed)
    {
        if (passed)
        {
            Console.WriteLine($"PASS {label}");
            return 0;
        }

        Console.WriteLine($"FAIL {label}");
        return 1;
    }
}
