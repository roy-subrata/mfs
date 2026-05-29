using MediatR;
using MFS.SharedKernel.Application;

namespace MFS.Collections.Application.Commands.PostCollectionSheet;

public sealed record PostCollectionSheetCommand(int SheetId) : IRequest<Result>;
