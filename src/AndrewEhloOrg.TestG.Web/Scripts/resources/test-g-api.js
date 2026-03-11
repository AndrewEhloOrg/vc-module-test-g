angular.module('AndrewEhloOrg.TestG')
    .factory('AndrewEhloOrg.TestG.webApi', ['$resource', function ($resource) {
        return $resource('api/test-g');
    }]);
