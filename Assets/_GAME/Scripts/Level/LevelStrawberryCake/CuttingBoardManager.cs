using UnityEngine;

namespace _GAME.Scripts.Level.LevelStrawberryCake
{
    public class CuttingBoardManager
    {
        public enum CuttingState
        {
            WaitingForItem,      // Chờ strawberry từ tray1
            ItemOnBoard,         // Có strawberry trên board, chờ cut
            ItemCut,             // Đã cắt, chờ chuyển sang tray2
        }
    
        public CuttingState currentState = CuttingState.WaitingForItem;
        public StrawberryItem currentItem;
        public int totalItemsToProcess;
        public int itemsCompleted = 0;
        private Vector3 cuttingBoardPosition;
        public bool CanPlaceItemOnBoard()
        {
            return currentState == CuttingState.WaitingForItem;
        }
    
        public bool CanCutItem()
        {
            return currentState == CuttingState.ItemOnBoard && currentItem != null;
        }
    
        public bool CanMoveFromBoard()
        {
            return currentState == CuttingState.ItemCut && currentItem != null;
        }
    
        public void OnItemPlacedOnBoard(StrawberryItem item)
        {
            currentItem = item;
            currentState = CuttingState.ItemOnBoard;
            Debug.Log($"Item placed on board: {item.name}");
        }
        
        public void SetCuttingBoardPosition(Vector3 position)
        {
            cuttingBoardPosition = position;
        }
    
        public void OnItemCut()
        {
            if (currentItem != null)
            {
                currentItem.SetCut(true);
                currentState = CuttingState.ItemCut;
                Debug.Log($"Item cut: {currentItem.name}");
            }
        }
    
        public void OnItemMovedToTray2()
        {
            currentItem = null;
            currentState = CuttingState.WaitingForItem;
            itemsCompleted++;
            Debug.Log($"Item moved to tray2. Progress: {itemsCompleted}/{totalItemsToProcess}");
        }
    
        public bool IsAllItemsCompleted()
        {
            return itemsCompleted >= totalItemsToProcess;
        }
    }
}
