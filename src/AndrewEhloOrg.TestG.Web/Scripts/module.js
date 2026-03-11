// Call this to register your module to main application
var moduleName = 'AndrewEhloOrg.TestG';

if (AppDependencies !== undefined) {
    AppDependencies.push(moduleName);
}

angular.module(moduleName, [])
    .config(['$stateProvider',
        function ($stateProvider) {
            $stateProvider
                .state('workspace.TestGState', {
                    url: '/test-g',
                    templateUrl: '$(Platform)/Scripts/common/templates/home.tpl.html',
                    controller: [
                        'platformWebApp.bladeNavigationService',
                        function (bladeNavigationService) {
                            var newBlade = {
                                id: 'blade1',
                                controller: 'AndrewEhloOrg.TestG.helloWorldController',
                                template: 'Modules/$(AndrewEhloOrg.TestG)/Scripts/blades/hello-world.html',
                                isClosingDisabled: true,
                            };
                            bladeNavigationService.showBlade(newBlade);
                        }
                    ]
                });
        }
    ])
    .run(['platformWebApp.mainMenuService', '$state',
        function (mainMenuService, $state) {
            //Register module in main menu
            var menuItem = {
                path: 'browse/test-g',
                icon: 'fa fa-cube',
                title: 'TestG',
                priority: 100,
                action: function () { $state.go('workspace.TestGState'); },
                permission: 'test-g:access',
            };
            mainMenuService.addMenuItem(menuItem);
        }
    ]);
