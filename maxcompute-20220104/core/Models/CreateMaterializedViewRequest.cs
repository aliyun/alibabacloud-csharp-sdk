// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.MaxCompute20220104.Models
{
    public class CreateMaterializedViewRequest : TeaModel {
        /// <summary>
        /// <para>The JSON request body. name is the name of the new view, and id is the recommendation identifier. You can specify lifeCycle in days, refreshIntervalMin in minutes, or refreshCron as a cron expression.</para>
        /// 
        /// <b>Example:</b>
        /// <para>{&quot;name&quot;:&quot;mv_sales_daily&quot;,&quot;id&quot;:&quot;a7b1d9e0f43c25a8&quot;,&quot;lifeCycle&quot;:&quot;30&quot;,&quot;refreshIntervalMin&quot;:&quot;60&quot;}</para>
        /// </summary>
        [NameInMap("body")]
        [Validation(Required=false)]
        public string Body { get; set; }

        /// <summary>
        /// <para>The name of the schema to which the materialized view belongs.</para>
        /// 
        /// <b>Example:</b>
        /// <para>default</para>
        /// </summary>
        [NameInMap("schema")]
        [Validation(Required=false)]
        public string Schema { get; set; }

    }

}
