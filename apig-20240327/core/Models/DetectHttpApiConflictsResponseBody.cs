// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.APIG20240327.Models
{
    public class DetectHttpApiConflictsResponseBody : TeaModel {
        /// <summary>
        /// <para>The request status code. Ok indicates a successful call. To check whether conflicts are detected, view data.items.</para>
        /// 
        /// <b>Example:</b>
        /// <para>Ok</para>
        /// </summary>
        [NameInMap("code")]
        [Validation(Required=false)]
        public string Code { get; set; }

        /// <summary>
        /// <para>The conflict detection result. You can use items to find existing resources that conflict with the detection target by domain name.</para>
        /// 
        /// <b>Example:</b>
        /// <para>{&quot;items&quot;:[{&quot;domainInfo&quot;:{&quot;domainId&quot;:&quot;d-cr62ts5lhtglnum***&quot;,&quot;name&quot;:&quot;api.example.com&quot;},&quot;conflicts&quot;:[{&quot;resourceType&quot;:&quot;HttpApiRoute&quot;,&quot;resourceId&quot;:&quot;api-crdclqllhtggm***&quot;,&quot;resourceName&quot;:&quot;order-service&quot;,&quot;routeInfo&quot;:{&quot;routeId&quot;:&quot;hr-cr82undlhtgrp6a***&quot;,&quot;name&quot;:&quot;list-orders&quot;},&quot;details&quot;:[{&quot;level&quot;:&quot;Critical&quot;,&quot;conflictingMatch&quot;:{&quot;match&quot;:{&quot;path&quot;:{&quot;type&quot;:&quot;Exact&quot;,&quot;value&quot;:&quot;/orders&quot;},&quot;methods&quot;:[&quot;GET&quot;],&quot;ignoreUriCase&quot;:false}},&quot;detectedMatch&quot;:{&quot;match&quot;:{&quot;path&quot;:{&quot;type&quot;:&quot;Exact&quot;,&quot;value&quot;:&quot;/orders&quot;},&quot;methods&quot;:[&quot;GET&quot;],&quot;ignoreUriCase&quot;:false}}}]}]}]}</para>
        /// </summary>
        [NameInMap("data")]
        [Validation(Required=false)]
        public DetectHttpApiConflictsResponseBodyData Data { get; set; }
        public class DetectHttpApiConflictsResponseBodyData : TeaModel {
            /// <summary>
            /// <para>The list of conflicts grouped by domain name. Each group lists the resources and rules that conflict under the domain name.</para>
            /// 
            /// <b>Example:</b>
            /// <para>[{&quot;domainInfo&quot;:{&quot;domainId&quot;:&quot;d-cr62ts5lhtglnum***&quot;,&quot;name&quot;:&quot;api.example.com&quot;},&quot;conflicts&quot;:[{&quot;resourceType&quot;:&quot;HttpApiRoute&quot;,&quot;resourceId&quot;:&quot;api-crdclqllhtggm***&quot;,&quot;resourceName&quot;:&quot;order-service&quot;,&quot;routeInfo&quot;:{&quot;routeId&quot;:&quot;hr-cr82undlhtgrp6a***&quot;,&quot;name&quot;:&quot;list-orders&quot;},&quot;details&quot;:[{&quot;level&quot;:&quot;Critical&quot;,&quot;conflictingMatch&quot;:{&quot;match&quot;:{&quot;path&quot;:{&quot;type&quot;:&quot;Exact&quot;,&quot;value&quot;:&quot;/orders&quot;},&quot;methods&quot;:[&quot;GET&quot;],&quot;ignoreUriCase&quot;:false}},&quot;detectedMatch&quot;:{&quot;match&quot;:{&quot;path&quot;:{&quot;type&quot;:&quot;Exact&quot;,&quot;value&quot;:&quot;/orders&quot;},&quot;methods&quot;:[&quot;GET&quot;],&quot;ignoreUriCase&quot;:false}}}]}]}]</para>
            /// </summary>
            [NameInMap("items")]
            [Validation(Required=false)]
            public List<ApiRouteConflictInfo> Items { get; set; }

        }

        /// <summary>
        /// <para>The request-level error message, which can be used to locate the cause when a call fails.</para>
        /// 
        /// <b>Example:</b>
        /// <para>parameter routeId or restApiConfig should not be empty.</para>
        /// </summary>
        [NameInMap("message")]
        [Validation(Required=false)]
        public string Message { get; set; }

        /// <summary>
        /// <para>The unique identifier of the request, which can be used to troubleshoot call issues.</para>
        /// 
        /// <b>Example:</b>
        /// <para>393E2630-DBE7-5221-AB35-9E740675491A</para>
        /// </summary>
        [NameInMap("requestId")]
        [Validation(Required=false)]
        public string RequestId { get; set; }

    }

}
