(function () {
    function setCookie(name,value) {
        document.cookie = name + "=" + value;
    }

    function eraseCookie(name) {
        setCookie(name,"");
    }

    function setTokenCookie()
    {
        var configObj = JSON.parse(localStorage.getItem("authorized"))

        if(Object.keys(configObj).length === 0) return;

        if(!configObj.clientCredential)
        {
            setCookie("token", configObj?.oauth2.token.access_token)
        }
        else
        {
            setCookie("token", configObj?.clientCredential.token.access_token)
        }
    }

    eraseCookie("token");
    setTokenCookie();

    const overrider = () => {
        const swagger = window.ui;
        if (!swagger) {
            console.error('Swagger wasn\'t found');
            return;
        }

        reloadSchemaOnAuth(swagger);
    }

    // makes that once user triggers performs authorization,
    // the schema will be reloaded from backend url
    const reloadSchemaOnAuth = (swagger) => {
        console.log("RELOADING...")
        const getCurrentUrl = () => {
            const spec = swagger.getState()._root.entries.find(e => e[0] === 'spec');
            if (!spec) return undefined;

            const url = spec[1]._root.entries.find(e => e[0] === 'url');
            if (!url) return undefined;

            return url[1];
        }
        const reload = () => {
            const url = getCurrentUrl();
            if (url) {
                swagger.specActions.download(url);
            }
        };

        const handler = (caller, args) => {
            const result = caller(args);
            console.log(result.type);
            if(result.type == "authorize_oauth2")
            {
                setCookie("token", result.payload.token);
                location.reload();
            }
            else if (result.then) {
                result.then(() => reload())
            } else {
                reload();
            }
            return result;
        }

        const auth = swagger.authActions.authorize;

        const oauth2 =  swagger.authActions.authorizeOauth2;
        swagger.authActions.authorizeOauth2 = (args) => {
            console.log("oauth2")
            handler(oauth2, args);
        }

        swagger.authActions.authorize = (args) => {
            console.log("authorize")
            setTokenCookie();
            handler(auth, args);
        }

        const logout = swagger.authActions.logout;
        swagger.authActions.logout = (args) => {
            console.log("logout")
            eraseCookie("token");
            handler(logout, args);
        };
    };

    // append to event right after SwaggerUIBundle initialized
    window.addEventListener('load', () => setTimeout(overrider, 0), false);
}());

