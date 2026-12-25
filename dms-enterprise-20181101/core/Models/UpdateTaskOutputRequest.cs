// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Dms_enterprise20181101.Models
{
    public class UpdateTaskOutputRequest : TeaModel {
        /// <summary>
        /// <para>The node ID. You can call the <a href="https://help.aliyun.com/document_detail/424711.html">GetTaskInstanceRelation</a> operation to obtain this parameter.</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>14059</para>
        /// </summary>
        [NameInMap("NodeId")]
        [Validation(Required=false)]
        public string NodeId { get; set; }

        /// <summary>
        /// <para>The node output variable.</para>
        /// 
        /// <b>Example:</b>
        /// <para>{&quot;outputs&quot;:[{&quot;row&quot;:0, &quot;column&quot;:-1,&quot;combiner&quot;:&quot;,&quot;}&quot;extractMethod&quot;:&quot;{&quot;row&quot;:0,&quot;column&quot;:-1,&quot;combiner&quot;:&quot;,&quot;}&quot;,   &quot;variableName&quot;:&quot;var&quot;, // variable  &quot;description&quot;:&quot;For demo&quot; // variable description}]}</para>
        /// </summary>
        [NameInMap("NodeOutput")]
        [Validation(Required=false)]
        public string NodeOutput { get; set; }

        /// <summary>
        /// <para>The tenant ID.</para>
        /// <remarks>
        /// <para>You can move the pointer over the profile picture in the upper-right corner of the console and view the tenant ID. For more information, see <a href="https://help.aliyun.com/document_detail/181330.html">View tenant information</a>.</para>
        /// </remarks>
        /// 
        /// <b>Example:</b>
        /// <para>3***</para>
        /// </summary>
        [NameInMap("Tid")]
        [Validation(Required=false)]
        public long? Tid { get; set; }

    }

}
