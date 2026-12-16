// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.APIG20240327.Models
{
    public class DataResultsValue : TeaModel {
        /// <summary>
        /// <para>The route ID corresponding to this result, which is consistent with the key in results.</para>
        /// 
        /// <b>Example:</b>
        /// <para>hr-cr82undlhtgr01****</para>
        /// </summary>
        [NameInMap("routeId")]
        [Validation(Required=false)]
        public string RouteId { get; set; }

        /// <summary>
        /// <para>The final deletion result of the route. A value of Succeeded indicates that the route is successfully deleted. A value of Failed indicates that the route fails to be deleted.</para>
        /// 
        /// <b>Example:</b>
        /// <para>Succeeded</para>
        /// </summary>
        [NameInMap("status")]
        [Validation(Required=false)]
        public string Status { get; set; }

        /// <summary>
        /// <para>The cause of the deletion failure for the route. This field is returned only when status is Failed.</para>
        /// 
        /// <b>Example:</b>
        /// <para>ErrorType: Conflict, ErrorCode: DeleteRouteRequireUndeployed, Message: the route orders is in status Deployed, please undeploy it before deleting., Params: [orders Deployed]</para>
        /// </summary>
        [NameInMap("errorMessage")]
        [Validation(Required=false)]
        public string ErrorMessage { get; set; }

        /// <summary>
        /// <para>The reason why the route is skipped. This parameter is returned only when status is Skipped.</para>
        /// 
        /// <b>Example:</b>
        /// <para>route is NotDeployed based on the deploy status read in this batch, no undeploy action is required</para>
        /// </summary>
        [NameInMap("skipReason")]
        [Validation(Required=false)]
        public string SkipReason { get; set; }

    }

}
