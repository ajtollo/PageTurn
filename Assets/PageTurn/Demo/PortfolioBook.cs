using System;
using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace PageTurn.Demo
{
    /// A portfolio you can leaf through. Swap the pictures in the book's Pages list for your own.
    public class PortfolioBook : MonoBehaviour, ITour, IDragHandler, IBeginDragHandler, IEndDragHandler, IPointerMoveHandler, IPointerClickHandler
    {
        public PageBook Book; public Button Next, Prev, Look; public TMP_Text Where, LookName; public Camera Cam; public Color[] Walls, Covers; float start; int dir; bool dragged;
        void Start() { Next.onClick.AddListener(Book.Next); Prev.onClick.AddListener(Book.Prev); Look.onClick.AddListener(() => SetLook(((int)Book.Paper + 1) % 5)); Book.Turned += _ => Tell(); Tell(); }
        void Tell() => Where.text = "Pages " + (Book.Spread * 2 + 1) + " - " + (Book.Spread * 2 + 2);
        public void SetLook(int k) { Book.Paper = (PaperStyle)k; Book.Cover = Covers[k]; Cam.backgroundColor = Walls[k]; Book.Refresh(); LookName.text = "Look: " + Book.Paper; }
        public void OnBeginDrag(PointerEventData e) { start = e.pressPosition.x; dir = 0; dragged = true; }
        public void OnDrag(PointerEventData e) { float d = (start - e.position.x) / (Screen.width * 0.55f); if (dir == 0) dir = d > 0 ? 1 : -1; Book.Drag(dir, d * dir); }
        public void OnEndDrag(PointerEventData e) { Book.Release(); }
        public void OnPointerMove(PointerEventData e) => Book.Peek(e.position.x > Screen.width * 0.6f);
        public void OnPointerClick(PointerEventData e) { if (dragged) { dragged = false; return; } if (e.position.x > Screen.width / 2f) Book.Next(); else Book.Prev(); }
        public IEnumerator Tour(Func<string, IEnumerator> shot)
        {
            Book.Peek(true); yield return new WaitForSecondsRealtime(0.8f); yield return shot("PageTurn-1-peek"); Book.Next(); yield return new WaitForSecondsRealtime(0.3f); yield return shot("PageTurn-2-turning"); yield return new WaitForSecondsRealtime(0.9f); yield return shot("PageTurn-3-next");
            for (int k = 1; k < 5; k++) { SetLook(k); if (k % 2 == 0) Book.Prev(); else Book.Next(); yield return new WaitForSecondsRealtime(0.42f); yield return shot("PageTurn-look-" + (PaperStyle)k); yield return new WaitForSecondsRealtime(0.8f); }
        }
    }
}
