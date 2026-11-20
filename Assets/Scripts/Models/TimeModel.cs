
using System;
using System.Threading;
using Core.Utils;
using Cysharp.Threading.Tasks;
using Models.Interfaces;
using UniRx;

namespace Models
{
    public sealed class TimeModel : ITimeModel
    {
        private readonly ReactiveProperty<int> _gameTime = new();
        private readonly CancellationTokenSource _cancellationTokenSource = new();

        public IObservable<int> GameTime => _gameTime;

        public void Initialize()
        {
            CountTime(_cancellationTokenSource.Token).Forget();
        }

        private async UniTask CountTime(CancellationToken token)
        {
            try
            {
                while (!token.IsCancellationRequested)
                {
                    await UniTask.Delay(
                        NumericConstants.One * 1000,
                        cancellationToken: token);

                    _gameTime.Value++;
                }
            }
            catch (OperationCanceledException)
            {
                // Асинхронная операция отменена
            }
        }

        public void Dispose()
        {
            _cancellationTokenSource.Cancel();
            _cancellationTokenSource.Dispose();
            _gameTime.Dispose();
        }
    }
}
