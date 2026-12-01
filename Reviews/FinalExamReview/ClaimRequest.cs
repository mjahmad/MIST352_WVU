public class ClaimRequest
{
    // 1. Fields
    private string claimantName;
    private string providedDetail;
    private FoundItem? item; // A draft can exist before an item is selected.
    public bool IsApproved;

    // 2. Properties
    public string ClaimantName
    {
        get { return claimantName; }
        set { claimantName = value; }
    }

    public string ProvidedDetail
    {
        get { return providedDetail; }
        set { providedDetail = value; }
    }

    public FoundItem? Item
    {
        get { return item; }
        set { item = value; }
    }

    // 3. Constructors
    public ClaimRequest()
    {
        claimantName = "Unknown claimant";
        providedDetail = "";
        item = null;
        IsApproved = false;
    }

    public ClaimRequest(string claimantName, string providedDetail, FoundItem item)
    {
        this.claimantName = claimantName;
        this.providedDetail = providedDetail;
        this.item = item;
        IsApproved = false;
    }

    // 4. Methods
    public bool DetailsMatch()
    {
        return item != null && item.MatchesDetail(providedDetail);
    }

    public bool CanApprove()
    {
        return item != null && !item.IsClaimed && DetailsMatch();
    }

    public bool Approve()
    {
        // Check for an item before trying to call one of its methods.
        if (item == null || !CanApprove())
        {
            return false;
        }

        IsApproved = item.MarkClaimed();
        return IsApproved;
    }

    public string GetClaimSummary()
    {
        string itemName = "No item selected";
        if (item != null)
        {
            itemName = item.ItemName;
        }

        return $"Claimant: {claimantName}, Item: {itemName}, Approved: {IsApproved}";
    }

    // E09: A constructor has the class name and no return type.
    // public void ClaimRequest() { }
    // Fix: remove void. The working ClaimRequest() is already defined above.
}
