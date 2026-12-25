// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Dms_enterprise20181101.Models
{
    public class UpdateTaskContentV2Request : TeaModel {
        /// <summary>
        /// <para>The updated configuration content of the node.</para>
        /// <remarks>
        /// <para>If the SQL type in the configuration content is SELECT, convert it to INSERT or CREATE.</para>
        /// </remarks>
        /// 
        /// <b>Example:</b>
        /// <para>{ &quot;dbId&quot;: 521****, &quot;sql&quot;:&quot; INSERT/CREATE SQL&quot;,   &quot;dbType&quot;:&quot;mysql&quot; }</para>
        /// </summary>
        [NameInMap("NodeContent")]
        [Validation(Required=false)]
        public string NodeContent { get; set; }

        /// <summary>
        /// <para>The ID of the node. You can call the <a href="https://help.aliyun.com/document_detail/424711.html">GetTaskInstanceRelation</a> API operation to obtain the value of this parameter.</para>
        /// 
        /// <b>Example:</b>
        /// <para>449***</para>
        /// </summary>
        [NameInMap("NodeId")]
        [Validation(Required=false)]
        public string NodeId { get; set; }

    }

}
