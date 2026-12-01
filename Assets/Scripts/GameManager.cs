using System.Collections.Generic;
using UnityEngine;

public class GameManager : MonoBehaviour
{

    [SerializeField] 
    private bool testMode = true;
    
    // 2D array holding the board's logical state
    private Piece[,] board = new Piece[8, 8];

    public GameObject highlightPrefab;

    // Piece prefabs
    [Header("White Pieces")] public GameObject whitePawnPrefab;
    public GameObject whiteRookPrefab;
    public GameObject whiteKnightPrefab;
    public GameObject whiteBishopPrefab;
    public GameObject whiteQueenPrefab;
    public GameObject whiteKingPrefab;

    [Header("Black Pieces")] public GameObject blackPawnPrefab;
    public GameObject blackRookPrefab;
    public GameObject blackKnightPrefab;
    public GameObject blackBishopPrefab;
    public GameObject blackQueenPrefab;
    public GameObject blackKingPrefab;

    // The piece currently selected by the player
    private Piece activePiece;

    private bool whiteToMove = true;

    // All the active highlights
    private List<GameObject> activeHighlights = new List<GameObject>();

    void Start()
    {
        if (testMode)
        {
            // Test setup for individual piece movement.
            
            SpawnSinglePiece(whiteKnightPrefab, 3, 3);
            SpawnSinglePiece(blackQueenPrefab, 5, 3);
            
        }
        else
        {
            SetupBoard();
        }
    }

    // Sets up the starting positions of all the pieces on the board
    private void SetupBoard()
    {
        // Spawn White back Pieces ( Row 0 )
        SpawnSinglePiece(whiteRookPrefab, 0, 0, 1);
        SpawnSinglePiece(whiteKnightPrefab, 1, 0, 1);
        SpawnSinglePiece(whiteBishopPrefab, 2, 0, 1);
        SpawnSinglePiece(whiteQueenPrefab, 3, 0);
        SpawnSinglePiece(whiteKingPrefab, 4, 0);
        SpawnSinglePiece(whiteBishopPrefab, 5, 0, 2);
        SpawnSinglePiece(whiteKnightPrefab, 6, 0, 2);
        SpawnSinglePiece(whiteRookPrefab, 7, 0, 2);


        // Spawn White Pawns ( Row 1 )
        for (int i = 0; i < 8; i++)
        {
            SpawnSinglePiece(whitePawnPrefab, i, 1, i + 1);
        }

        // Spawn Black Pawns ( Row 6 )
        for (int i = 0; i < 8; i++)
        {
            SpawnSinglePiece(blackPawnPrefab, i, 6, i + 1);
        }

        // Spawn Black back Pieces ( Row 7 )
        SpawnSinglePiece(blackRookPrefab, 0, 7, 1);
        SpawnSinglePiece(blackKnightPrefab, 1, 7, 1);
        SpawnSinglePiece(blackBishopPrefab, 2, 7, 1);
        SpawnSinglePiece(blackQueenPrefab, 3, 7);
        SpawnSinglePiece(blackKingPrefab, 4, 7);
        SpawnSinglePiece(blackBishopPrefab, 5, 7, 2);
        SpawnSinglePiece(blackKnightPrefab, 6, 7, 2);
        SpawnSinglePiece(blackRookPrefab, 7, 7, 2);
    }

    // Helper: Spawns a piece and registers it to the board array.
    private void SpawnSinglePiece(GameObject piecePrefab, int x, int y, int pieceNo = 0)
    {
        // 1. Spawn visual object.
        GameObject pieceGameObject = Instantiate(piecePrefab, new Vector3(x, y, 0), Quaternion.identity);


        // 2. Setup name.
        string finalName = piecePrefab.name;
        if (pieceNo > 0)
        {
            finalName = finalName + "_" + pieceNo;
        }

        pieceGameObject.name = finalName;
        
        // 3. Get the piece script.
        Piece piece = pieceGameObject.GetComponent<Piece>();

        // 4. Update internal coordinates.
        piece.posX = x;
        piece.posY = y;

        // 5. Register to board.
        board[x, y] = piece;
    }

    // Retrieves and highlights all available moves.
    public void SelectPiece(Piece clickedPiece)
    {

        if (clickedPiece.isWhite != whiteToMove)
        {
            return;
        }
        
        
        // 1. Clear any existing highlights from a previous selection
        ClearAllHighlights();

        // 2. Register the newly clicked piece
        activePiece = clickedPiece;

        // 3. Highlight the square the piece is currently standing on
        HighlightSquare(activePiece.posX, activePiece.posY);

        // 4. Retrieve all legal moves for this specific piece
        List<Vector2Int> availableMoves = activePiece.GetAvailableMoves(board);

        // 5. Highlight every square the piece can legally move to
        foreach (Vector2Int move in availableMoves)
        {
            HighlightSquare(move.x, move.y);
        }

        // 6. Log the selection to the console for debugging
        //Debug.Log("Selected Piece is " + activePiece.gameObject.name);
    }

    // Helper: Highlights a board position.
    private void HighlightSquare(int x, int y)
    {
        activeHighlights.Add(Instantiate(highlightPrefab, new Vector3(x, y, 0), Quaternion.identity));
    }

    // Helper: Removes all currently displayed highlights.
    private void ClearAllHighlights()
    {
        foreach (GameObject h in activeHighlights)
        {
            Destroy(h);
        }

        activeHighlights.Clear();
    }

    // Moves the active piece to a coordinate
    public void MovePiece(Vector2Int pos)
    {

        // 1. Get the piece occupying the destination square
        Piece target = board[pos.x, pos.y];
        
        // 2. Move the active piece to an empty square
        if (target == null)
        {
            // 3. Move the piece visually
            activePiece.transform.position = new Vector3(pos.x, pos.y, 0);

            // 4. Update the board array
            board[activePiece.posX, activePiece.posY] = null;
            board[pos.x, pos.y] = activePiece;
            
            // 5. Update the piece's internal coordinates
            activePiece.posX = pos.x;
            activePiece.posY = pos.y;

            // 6. Mark the pawn as moved
            if (activePiece is Pawn)
            {
                activePiece.hasMoved = true;
            }
            
            // 7. Clear the selection and highlights
            activePiece = null;
            ClearAllHighlights();

            whiteToMove = !whiteToMove;

        } else if (target.isWhite != activePiece.isWhite)
        {
            // 3. Capture the opposing piece and move the active piece
            activePiece.transform.position = new Vector3(pos.x, pos.y, 0);

            // 4. Update the board array
            board[activePiece.posX, activePiece.posY] = null;
            Destroy(board[pos.x, pos.y].gameObject);
            board[pos.x, pos.y] = activePiece;
            
            // 5. Update the piece's internal coordinates
            activePiece.posX = pos.x;
            activePiece.posY = pos.y;

            // 6. Mark the pawn as moved
            if (activePiece is Pawn)
            {
                activePiece.hasMoved = true;
            }
            
            // 7. Clear the selection and highlights
            activePiece = null;
            ClearAllHighlights();

            whiteToMove = !whiteToMove;
            
        }
    }
}