// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.APIG20240327.Models
{
    public class BatchDeleteHttpApiRoutesRequest : TeaModel {
        /// <summary>
        /// <para>Specifies whether to delete all routes under the HTTP API. Default value: false. If this parameter is set to false, routes are selected based on routeIds. If this parameter is set to true, all routes are processed even if routeIds is specified.</para>
        /// 
        /// <b>Example:</b>
        /// <para>false</para>
        /// </summary>
        [NameInMap("deleteAll")]
        [Validation(Required=false)]
        public bool? DeleteAll { get; set; }

        /// <summary>
        /// <para>The list of IDs of the routes to be deleted. You can query the IDs by calling ListHttpApiRoutes. If deleteAll is set to false or not specified, you must specify at least one route ID that belongs to the HTTP API. Duplicate IDs are processed only once.</para>
        /// 
        /// <b>Example:</b>
        /// <para>[&quot;hr-cr82undlhtgr01****&quot;,&quot;hr-cr82undlhtgr02****&quot;]</para>
        /// </summary>
        [NameInMap("routeIds")]
        [Validation(Required=false)]
        public List<string> RouteIds { get; set; }

    }

}
