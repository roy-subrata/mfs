using MediatR;
using MFS.SharedKernel.Application;

namespace MFS.Collections.Application.Commands.SubmitCollectionSheet;

public sealed record SubmitCollectionSheetCommand(int SheetId) : IRequest<Result>;
