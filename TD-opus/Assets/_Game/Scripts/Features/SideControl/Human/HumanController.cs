using System.Collections.Generic;

namespace TD.Features
{
    /// <summary>Input code queues commands at frame rate, the match takes them at tick rate.</summary>
    public sealed class HumanController : ISideController
    {
        readonly CommandPort port;
        readonly Queue<Command> queue = new Queue<Command>();

        public CommandResult LastResult { get; private set; }
        public CommandType LastRejected { get; private set; }
        public int RejectedCount { get; private set; }

        public HumanController(CommandPort port) { this.port = port; }

        public void Enqueue(Command command) => queue.Enqueue(command);

        public void Tick(float dt)
        {
            while (queue.Count > 0)
            {
                Command c = queue.Dequeue();
                LastResult = port.Send(c);
                if (LastResult == CommandResult.Ok) continue;
                LastRejected = c.type;
                RejectedCount++;
            }
        }
    }
}
