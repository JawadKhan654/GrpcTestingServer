using Google.Protobuf.WellKnownTypes;
using Grpc.Core;

namespace NF42GrpcServerTesting.Services
{
    public class GrpcTestingServerClass : ALPRService.ALPRServiceBase
    {
        public override Task<ReturnBoolResponse> GetAlprConfiguration(
            Empty request,
            ServerCallContext context)
        {
            return Task.FromResult(new ReturnBoolResponse
            {
                ALPRConfigEnabled = false
            });
        }

        public override Task<ReturnStringResponse> SaveCapturePlate(
            AlprNF42Camera request,
            ServerCallContext context)
        {
            return Task.FromResult(new ReturnStringResponse
            {
                Response = "Saved successfully"
            });
        }
    }
}
