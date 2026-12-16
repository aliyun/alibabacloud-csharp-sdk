// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.APIG20240327.Models
{
    public class BatchDeleteHttpApiRoutesResponseBody : TeaModel {
        /// <summary>
        /// <para>The request status code. A value of Ok indicates that the request is successful. For the processing result of each route, see data.results.</para>
        /// 
        /// <b>Example:</b>
        /// <para>Ok</para>
        /// </summary>
        [NameInMap("code")]
        [Validation(Required=false)]
        public string Code { get; set; }

        /// <summary>
        /// <para>The deletion results and quantity statistics for the current batch of routes.</para>
        /// 
        /// <b>Example:</b>
        /// <para>{&quot;results&quot;:{&quot;hr-cr82undlhtgr01****&quot;:{&quot;routeId&quot;:&quot;hr-cr82undlhtgr01****&quot;,&quot;status&quot;:&quot;Succeeded&quot;},&quot;hr-cr82undlhtgr02****&quot;:{&quot;routeId&quot;:&quot;hr-cr82undlhtgr02****&quot;,&quot;status&quot;:&quot;Failed&quot;,&quot;errorMessage&quot;:&quot;ErrorType: Conflict, ErrorCode: DeleteRouteRequireUndeployed, Message: the route orders is in status Deployed, please undeploy it before deleting., Params: [orders Deployed]&quot;}},&quot;successCount&quot;:1,&quot;failedCount&quot;:1}</para>
        /// </summary>
        [NameInMap("data")]
        [Validation(Required=false)]
        public BatchDeleteHttpApiRoutesResponseBodyData Data { get; set; }
        public class BatchDeleteHttpApiRoutesResponseBodyData : TeaModel {
            /// <summary>
            /// <para>The number of routes that fail to be deleted. This value is returned after the synchronous deletion is complete.</para>
            /// 
            /// <b>Example:</b>
            /// <para>1</para>
            /// </summary>
            [NameInMap("failedCount")]
            [Validation(Required=false)]
            public int? FailedCount { get; set; }

            /// <summary>
            /// <para>The deletion results returned by route ID. Each key corresponds to a target route.</para>
            /// 
            /// <b>Example:</b>
            /// <para>{&quot;hr-cr82undlhtgr01****&quot;:{&quot;routeId&quot;:&quot;hr-cr82undlhtgr01****&quot;,&quot;status&quot;:&quot;Succeeded&quot;},&quot;hr-cr82undlhtgr02****&quot;:{&quot;routeId&quot;:&quot;hr-cr82undlhtgr02****&quot;,&quot;status&quot;:&quot;Failed&quot;,&quot;errorMessage&quot;:&quot;ErrorType: Conflict, ErrorCode: DeleteRouteRequireUndeployed, Message: the route orders is in status Deployed, please undeploy it before deleting., Params: [orders Deployed]&quot;}}</para>
            /// </summary>
            [NameInMap("results")]
            [Validation(Required=false)]
            public Dictionary<string, DataResultsValue> Results { get; set; }

            /// <summary>
            /// <para>The number of routes that are successfully deleted. This value is returned after the synchronous deletion is complete.</para>
            /// 
            /// <b>Example:</b>
            /// <para>1</para>
            /// </summary>
            [NameInMap("successCount")]
            [Validation(Required=false)]
            public int? SuccessCount { get; set; }

        }

        /// <summary>
        /// <para>The error message returned when the request fails. For the cause of failure of a single route, see the errorMessage field in the corresponding result.</para>
        /// 
        /// <b>Example:</b>
        /// <para>the route one or more requested routes is not found.</para>
        /// </summary>
        [NameInMap("message")]
        [Validation(Required=false)]
        public string Message { get; set; }

        /// <summary>
        /// <para>The unique identifier of the request, which can be used to troubleshoot call issues.</para>
        /// 
        /// <b>Example:</b>
        /// <para>3A164B87-7D8E-4C42-A818-110000000001</para>
        /// </summary>
        [NameInMap("requestId")]
        [Validation(Required=false)]
        public string RequestId { get; set; }

    }

}
