// Copyright (c) Microsoft Corporation
// The Microsoft Corporation licenses this file to you under the MIT license.
// See the LICENSE file in the project root for more information.

using Microsoft.CommandPalette.Extensions;
using Microsoft.CommandPalette.Extensions.Toolkit;

namespace CmdPalAskSomeone;

public partial class CmdPalAskSomeoneCommandsProvider : CommandProvider
{
    private readonly ICommandItem[] _commands;

    public CmdPalAskSomeoneCommandsProvider()
    {
        DisplayName = "Ask Someone";
        Icon = IconHelpers.FromRelativePath("Assets\\StoreLogo.png");
        _commands = [
            new CommandItem(new CmdPalAskSomeonePage()) { Title = DisplayName },
        ];
    }

    public override ICommandItem[] TopLevelCommands()
    {
        return _commands;
    }

}
