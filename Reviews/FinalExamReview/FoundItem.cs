using System;

public class FoundItem
{
    // 1. Fields
    private string itemName;
    private string storageLocation;
    private string identifyingDetail;
    public bool IsClaimed;

    // 2. Properties
    public string ItemName
    {
        get { return itemName; }
        set
        {
            if (!string.IsNullOrWhiteSpace(value))
            {
                itemName = value;
            }
        }
    }

    public string StorageLocation
    {
        get { return storageLocation; }
        set
        {
            if (!string.IsNullOrWhiteSpace(value))
            {
                storageLocation = value;
            }
        }
    }

    public string IdentifyingDetail
    {
        get { return identifyingDetail; }
        set { identifyingDetail = value; }
    }

    // 3. Constructors
    public FoundItem()
    {
        itemName = "Unknown item";
        storageLocation = "Front desk";
        identifyingDetail = "";
        IsClaimed = false;
    }

    // Start with the defaults, then apply the supplied values.
    public FoundItem(string itemName, string storageLocation,
                     string identifyingDetail) : this()
    {
        ItemName = itemName;
        StorageLocation = storageLocation;
        IdentifyingDetail = identifyingDetail;
    }

    // 4. Methods
    public bool MatchesDetail(string detail)
    {
        return !string.IsNullOrWhiteSpace(detail) && detail == identifyingDetail;
    }

    public void MoveTo(string newLocation)
    {
        StorageLocation = newLocation;
    }

    public bool MarkClaimed()
    {
        if (IsClaimed)
        {
            return false;
        }

        IsClaimed = true;
        return true;
    }

    public string GetItemSummary()
    {
        return $"Item: {itemName}, Location: {storageLocation}, Claimed: {IsClaimed}";
    }
}
