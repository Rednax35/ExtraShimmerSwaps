{
  description = "FNA .NET Development Environment";

  inputs = {
    nixpkgs.url = "github:nixos/nixpkgs/nixos-unstable";
    utils.url = "github:numtide/flake-utils";
  };

  outputs =
    {
      self,
      nixpkgs,
      utils,
    }:
    utils.lib.eachDefaultSystem (
      system:
      let
        pkgs = import nixpkgs { inherit system; };
        dotnetSdk = pkgs.dotnetCorePackages.sdk_8_0;
        nativeDeps = with pkgs; [
          faudio
          fna3d
        ];
      in
      {
        devShells.default = pkgs.mkShell {
          packages = [ dotnetSdk ] ++ nativeDeps;
          shellHook = ''
            export LD_LIBRARY_PATH="${pkgs.lib.makeLibraryPath nativeDeps}:$LD_LIBRARY_PATH"
            export DOTNET_ROOT="${dotnetSdk}"
          '';
        };
      }
    );
}
