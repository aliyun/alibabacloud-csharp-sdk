// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.APIG20240327.Models
{
    public class DetectHttpApiConflictsRequest : TeaModel {
        /// <summary>
        /// <para>The conflict detection configuration before a REST API is published. When checking the current version, you can use gatewayId to specify the target gateway.</para>
        /// 
        /// <b>Example:</b>
        /// <para>{&quot;gatewayId&quot;:&quot;gw-cr68g1dlhtgm31f***&quot;}</para>
        /// </summary>
        [NameInMap("restApiConfig")]
        [Validation(Required=false)]
        public DetectHttpApiConflictsRequestRestApiConfig RestApiConfig { get; set; }
        public class DetectHttpApiConflictsRequestRestApiConfig : TeaModel {
            /// <summary>
            /// <para>The backend service scenario. For example, SingleService indicates a single service. Route conflict dry runs are performed based on route matching rules. You do not need to pass the backend service scenario.</para>
            /// 
            /// <b>Example:</b>
            /// <para>SingleService</para>
            /// </summary>
            [NameInMap("backendScene")]
            [Validation(Required=false)]
            public string BackendScene { get; set; }

            /// <summary>
            /// <para>The list of custom domain name IDs. When using gatewayId for a dry run, you can omit this field. The server reads the domain name configuration saved for the API in the target environment.</para>
            /// 
            /// <b>Example:</b>
            /// <para>[&quot;d-cr62ts5lhtglnum***&quot;]</para>
            /// </summary>
            [NameInMap("customDomainIds")]
            [Validation(Required=false)]
            public List<string> CustomDomainIds { get; set; }

            /// <summary>
            /// <para>The environment ID. When checking the current version, use gatewayId to locate the default environment of the gateway. Specifying only this environmentId cannot locate the detection target.</para>
            /// 
            /// <b>Example:</b>
            /// <para>env-cquqsollhtg***</para>
            /// </summary>
            [NameInMap("environmentId")]
            [Validation(Required=false)]
            public string EnvironmentId { get; set; }

            /// <summary>
            /// <para>The ID of the target gateway instance. If only the gateway ID is provided, the server uses the only valid default environment of the gateway. If the default environment cannot be found or multiple default environments exist, the request fails.</para>
            /// 
            /// <b>Example:</b>
            /// <para>gw-cr68g1dlhtgm31f***</para>
            /// </summary>
            [NameInMap("gatewayId")]
            [Validation(Required=false)]
            public string GatewayId { get; set; }

            /// <summary>
            /// <para>The list of backend service configurations. You do not need to specify this list for a conflict dry run, and the backend services of the API are not modified through this list.</para>
            /// 
            /// <b>Example:</b>
            /// <para>[{&quot;serviceId&quot;:&quot;svc-cr6pk4tlhtgm58e***&quot;,&quot;protocol&quot;:&quot;HTTP&quot;,&quot;port&quot;:8080,&quot;match&quot;:{&quot;default&quot;:true}}]</para>
            /// </summary>
            [NameInMap("serviceConfigs")]
            [Validation(Required=false)]
            public List<DetectHttpApiConflictsRequestRestApiConfigServiceConfigs> ServiceConfigs { get; set; }
            public class DetectHttpApiConflictsRequestRestApiConfigServiceConfigs : TeaModel {
                /// <summary>
                /// <para>The matching condition used to select the backend when traffic is distributed based on request content. For example, <c>{&quot;default&quot;:true}</c> indicates that this backend is used when no other conditions are met.</para>
                /// </summary>
                [NameInMap("match")]
                [Validation(Required=false)]
                public HttpApiBackendMatchConditions Match { get; set; }

                /// <summary>
                /// <para>The port number of the backend service. Omit this parameter when the service uses a dynamic port.</para>
                /// 
                /// <b>Example:</b>
                /// <para>8080</para>
                /// </summary>
                [NameInMap("port")]
                [Validation(Required=false)]
                public int? Port { get; set; }

                /// <summary>
                /// <para>The protocol used to access the backend service. Valid values: HTTP and HTTPS.</para>
                /// 
                /// <b>Example:</b>
                /// <para>HTTP</para>
                /// </summary>
                [NameInMap("protocol")]
                [Validation(Required=false)]
                public string Protocol { get; set; }

                /// <summary>
                /// <para>The ID of the backend service.</para>
                /// 
                /// <b>Example:</b>
                /// <para>svc-cr6pk4tlhtgm58e***</para>
                /// </summary>
                [NameInMap("serviceId")]
                [Validation(Required=false)]
                public string ServiceId { get; set; }

                /// <summary>
                /// <para>The version identifier of the backend service.</para>
                /// 
                /// <b>Example:</b>
                /// <para>v1</para>
                /// </summary>
                [NameInMap("version")]
                [Validation(Required=false)]
                public string Version { get; set; }

                /// <summary>
                /// <para>The weight of the service when traffic is distributed by ratio. Valid values: 1 to 100.</para>
                /// 
                /// <b>Example:</b>
                /// <para>49</para>
                /// </summary>
                [NameInMap("weight")]
                [Validation(Required=false)]
                public int? Weight { get; set; }

            }

        }

        /// <summary>
        /// <para>The ID of the route to be checked. Specify this parameter when checking an HTTP or WebSocket route. The route must belong to the API specified by the httpApiId path parameter.</para>
        /// 
        /// <b>Example:</b>
        /// <para>hr-cr82undlhtgrlejg***</para>
        /// </summary>
        [NameInMap("routeId")]
        [Validation(Required=false)]
        public string RouteId { get; set; }

    }

}
