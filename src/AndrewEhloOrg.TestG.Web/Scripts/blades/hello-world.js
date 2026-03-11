angular.module('AndrewEhloOrg.TestG')
    .controller('AndrewEhloOrg.TestG.helloWorldController', ['$scope', 'AndrewEhloOrg.TestG.webApi', function ($scope, api) {
        var blade = $scope.blade;
        blade.title = 'TestG';

        blade.refresh = function () {
            api.get(function (data) {
                blade.title = 'TestG.blades.hello-world.title';
                blade.data = data.result;
                blade.isLoading = false;
            });
        };

        blade.refresh();
    }]);
