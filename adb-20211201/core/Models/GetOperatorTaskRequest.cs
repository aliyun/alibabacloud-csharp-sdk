// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Adb20211201.Models
{
    public class GetOperatorTaskRequest : TeaModel {
        /// <summary>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>am-bp19aaaaaa****</para>
        /// </summary>
        [NameInMap("DBClusterId")]
        [Validation(Required=false)]
        public string DBClusterId { get; set; }

        /// <summary>
        /// <b>Example:</b>
        /// <para>true</para>
        /// </summary>
        [NameInMap("IncludeData")]
        [Validation(Required=false)]
        public bool? IncludeData { get; set; }

        /// <summary>
        /// <b>Example:</b>
        /// <para>[&quot;item_0&quot;,&quot;item_b&quot;]</para>
        /// </summary>
        [NameInMap("ItemIds")]
        [Validation(Required=false)]
        public string ItemIds { get; set; }

        /// <summary>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>op_9f1c2b3a4d5e6f708192a3b4c5d6e7f8</para>
        /// </summary>
        [NameInMap("TaskId")]
        [Validation(Required=false)]
        public string TaskId { get; set; }

    }

}
