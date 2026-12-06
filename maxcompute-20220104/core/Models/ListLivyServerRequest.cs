// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.MaxCompute20220104.Models
{
    public class ListLivyServerRequest : TeaModel {
        /// <summary>
        /// <para>The image type used to filter Livy servers. Valid values: 7u and 8u.</para>
        /// 
        /// <b>Example:</b>
        /// <para>8u</para>
        /// </summary>
        [NameInMap("imageType")]
        [Validation(Required=false)]
        public string ImageType { get; set; }

        /// <summary>
        /// <para>The configuration used to filter Livy servers. Pass a JSON object string where both keys and values are strings. The system performs an exact match based on the complete configuration. The order of keys does not affect the result.</para>
        /// 
        /// <b>Example:</b>
        /// <para>{&quot;livy.server.spark.total.capacity&quot;:&quot;50&quot;}</para>
        /// </summary>
        [NameInMap("livyConfig")]
        [Validation(Required=false)]
        public string LivyConfig { get; set; }

        /// <summary>
        /// <para>The name of the MaxCompute project used to filter Livy servers. The system performs an exact match based on the project name.</para>
        /// 
        /// <b>Example:</b>
        /// <para>spark_demo_project</para>
        /// </summary>
        [NameInMap("projectName")]
        [Validation(Required=false)]
        public string ProjectName { get; set; }

        /// <summary>
        /// <para>The name of the MaxCompute compute quota used to filter Livy servers. The system performs an exact match based on the quota name.</para>
        /// 
        /// <b>Example:</b>
        /// <para>spark_demo_quota</para>
        /// </summary>
        [NameInMap("quotaNickName")]
        [Validation(Required=false)]
        public string QuotaNickName { get; set; }

        /// <summary>
        /// <para>The status used to filter Livy servers. Valid values: Waiting, Starting, Running, Restarting, Terminating, Terminated, and Failed. If you do not specify this parameter, the results are not filtered by status.</para>
        /// 
        /// <b>Example:</b>
        /// <para>Running</para>
        /// </summary>
        [NameInMap("status")]
        [Validation(Required=false)]
        public string Status { get; set; }

    }

}
