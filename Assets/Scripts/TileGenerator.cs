using UnityEngine;
using UnityEngine.Tilemaps;

public class TileGenerator : MonoBehaviour
{
    public Tilemap tilemap;        // Assign your Tilemap component
    public Tilemap backgroundTilemap;
    public TileBase[] groundTiles;    // The tile to paint
    public TileBase[] backgroundTiles;
    public TileBase[] underGroundTiles;
    public Transform player;       // The player’s transform

    public int yLevel;         // Y-position of the ground (e.g., -1 means ground is below the player)
    public int tilesAhead = 15;      // How many tiles to generate ahead
    public int tilesBehind = 15;     // How many tiles to keep behind

    private int lastXTile;

    //Background scale
    public Transform backgroundSprite;
    public float yScale = 1f;             


    void Start()
    {
        lastXTile = GetPlayerTileX();
        yLevel = (int) player.position.y - 2;
        GenerateInitialGround();

    }

    void Update()
    {
        float playerX = player.position.x;
        float newWidth = Mathf.Abs(playerX) + 10f;

        backgroundSprite.localScale = new Vector3(newWidth, yScale, 1f);

        int currentX = GetPlayerTileX();

        if (currentX != lastXTile)
        {
            GenerateGroundBetween(lastXTile - 6, currentX + 6, yLevel, tilemap, groundTiles);
            for (int i = 1; i < 3; i++)
            {
                GenerateGroundBetween(lastXTile - 6, currentX + 6, yLevel - i, backgroundTilemap, underGroundTiles);
            }
            for (int i = 1; i < 12; i++)
            {
                GenerateGroundBetween(lastXTile - 6, currentX + 6, yLevel + i, backgroundTilemap, backgroundTiles);
            }
            lastXTile = currentX;
        }
    }

    int GetPlayerTileX()
    {
        return tilemap.WorldToCell(player.position).x;
    }

    void GenerateInitialGround()
    {
        int playerX = GetPlayerTileX();
        GenerateGroundBetween(playerX - tilesBehind - 3, playerX + tilesAhead, yLevel, tilemap, groundTiles);
        for (int i = 1; i < 3; i++)
        {
            GenerateGroundBetween(playerX - tilesBehind - 3, playerX + tilesAhead, yLevel - i, backgroundTilemap, underGroundTiles);
        }
        for (int i = 1; i < 12; i++)
        {
            GenerateGroundBetween(playerX - tilesBehind - 3, playerX + tilesAhead, yLevel + i, backgroundTilemap, backgroundTiles);
        }
    }

    void GenerateGroundBetween(int fromX, int toX, int y, Tilemap tilemapToAdd, TileBase[] tiles)
    {
        if (tiles.Length == 0)
            return;

        if (fromX > toX)
        {
            int temp = fromX;
            fromX = toX;
            toX = temp;
        }

        for (int x = fromX - tilesBehind; x <= toX + tilesAhead; x++)
        {
            Vector3Int pos = new Vector3Int(x,y, 0);

            if (!tilemapToAdd.HasTile(pos))
            {
                tilemapToAdd.SetTile(pos, RandomTile(tiles));
            }
        }
    }

    TileBase RandomTile(TileBase[] tiles)
    {
        return tiles[Random.Range(0, tiles.Length)];
    }
}
