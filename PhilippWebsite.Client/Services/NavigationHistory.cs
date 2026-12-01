
namespace PhilippWebsite.Client.Services
{
    public class NavigationHistory<T>
    {
        private readonly List<T> _historyList;
        private int _currentIndex;

        public T? Current => this._currentIndex >= 0 ? this._historyList[this._currentIndex] : default;

        public bool CanGoBackward => this._currentIndex > 0;
        public bool CanGoForward => this._currentIndex < this._historyList.Count - 1;


        public NavigationHistory()
        {
            this._historyList = new List<T>();
            this._currentIndex = -1;
        }

        public void Push(T item)
        {
            if (this._currentIndex >= 0 && EqualityComparer<T>.Default.Equals(this._historyList[this._currentIndex], item)) return;

            if (this._currentIndex < this._historyList.Count - 1)
            {
                this._historyList.RemoveRange(this._currentIndex + 1, this._historyList.Count - this._currentIndex - 1);
            }

            this._historyList.Add(item);
            this._currentIndex++;
        }

        public void Clear()
        {
            this._historyList.Clear();
            this._currentIndex = -1;
        }


        public T? GoBackward()
        {
            if (!this.CanGoBackward) return default;

            return this._historyList[--this._currentIndex];
        }
        
        public T? GoForward()
        {
            if (!this.CanGoForward) return default;

            return this._historyList[++this._currentIndex];
        }
    }
}
