// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.APIG20240327.Models
{
    public class BatchUndeployHttpApiRoutesResponseBody : TeaModel {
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
        /// <para>The undeployment results and quantity statistics for the current batch of routes.</para>
        /// 
        /// <b>Example:</b>
        /// <para>{&quot;results&quot;:{&quot;hr-cr82undlhtgr01****&quot;:{&quot;routeId&quot;:&quot;hr-cr82undlhtgr01****&quot;,&quot;status&quot;:&quot;Pending&quot;},&quot;hr-cr82undlhtgr02****&quot;:{&quot;routeId&quot;:&quot;hr-cr82undlhtgr02****&quot;,&quot;status&quot;:&quot;Skipped&quot;,&quot;skipReason&quot;:&quot;route is NotDeployed based on the deploy status read in this batch, no undeploy action is required&quot;}},&quot;skippedCount&quot;:1}</para>
        /// </summary>
        [NameInMap("data")]
        [Validation(Required=false)]
        public BatchUndeployHttpApiRoutesResponseBodyData Data { get; set; }
        public class BatchUndeployHttpApiRoutesResponseBodyData : TeaModel {
            /// <summary>
            /// <para>The number of routes that fail to be undeployed. This parameter is returned only in synchronous mode and is omitted in asynchronous mode.</para>
            /// 
            /// <b>Example:</b>
            /// <para>0</para>
            /// </summary>
            [NameInMap("failedCount")]
            [Validation(Required=false)]
            public int? FailedCount { get; set; }

            /// <summary>
            /// <para>The undeployment results returned by route ID. Each key corresponds to a target route.</para>
            /// 
            /// <b>Example:</b>
            /// <para>{&quot;hr-cr82undlhtgr01****&quot;:{&quot;routeId&quot;:&quot;hr-cr82undlhtgr01****&quot;,&quot;status&quot;:&quot;Pending&quot;},&quot;hr-cr82undlhtgr02****&quot;:{&quot;routeId&quot;:&quot;hr-cr82undlhtgr02****&quot;,&quot;status&quot;:&quot;Skipped&quot;,&quot;skipReason&quot;:&quot;route is NotDeployed based on the deploy status read in this batch, no undeploy action is required&quot;}}</para>
            /// </summary>
            [NameInMap("results")]
            [Validation(Required=false)]
            public Dictionary<string, DataResultsValue> Results { get; set; }

            /// <summary>
            /// <para>The number of routes whose status is Skipped. This parameter is returned in both synchronous and asynchronous modes. Skipped routes are counted separately.</para>
            /// 
            /// <b>Example:</b>
            /// <para>1</para>
            /// </summary>
            [NameInMap("skippedCount")]
            [Validation(Required=false)]
            public int? SkippedCount { get; set; }

            /// <summary>
            /// <para>The number of routes that are successfully undeployed. This parameter is returned only in synchronous mode and is omitted in asynchronous mode.</para>
            /// 
            /// <b>Example:</b>
            /// <para>1</para>
            /// </summary>
            [NameInMap("successCount")]
            [Validation(Required=false)]
            public int? SuccessCount { get; set; }

        }

        /// <summary>
        /// <para>The error message returned when the request fails. For the cause of failure of a single route, see the errorMessage of the corresponding result.</para>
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
