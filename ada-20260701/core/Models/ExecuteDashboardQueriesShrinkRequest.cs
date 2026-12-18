// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Ada20260701.Models
{
    public class ExecuteDashboardQueriesShrinkRequest : TeaModel {
        /// <summary>
        /// <para>Default value: <c>false</c>. If this parameter is set to <c>true</c> (only allowed for <c>EDIT</c> or <c>OWNER</c>), the results are automatically pinned to the target version and the current <c>FilterValues</c> are confirmed after all queries in the batch succeed. If the target is a published version, the data for readers is updated immediately.</para>
        /// 
        /// <b>Example:</b>
        /// <para>false</para>
        /// </summary>
        [NameInMap("AutoPin")]
        [Validation(Required=false)]
        public bool? AutoPin { get; set; }

        /// <summary>
        /// <para>The unique identifier of the target dashboard.</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>dash_0123456789abcdef0123456789abcdef</para>
        /// </summary>
        [NameInMap("DashboardId")]
        [Validation(Required=false)]
        public string DashboardId { get; set; }

        /// <summary>
        /// <para>The saved dashboard version number to which the queries to be executed belong. The value is a positive integer string.</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>2</para>
        /// </summary>
        [NameInMap("DashboardVersion")]
        [Validation(Required=false)]
        public string DashboardVersion { get; set; }

        /// <summary>
        /// <para>The filter value mapping used for this execution. The value is a JSON object string where the key is <c>filterId</c>. The size cannot exceed 2 MiB. If this parameter is not specified, the saved filter values of the target version are used.</para>
        /// 
        /// <b>Example:</b>
        /// <para>{&quot;region&quot;:&quot;cn-hangzhou&quot;}</para>
        /// </summary>
        [NameInMap("FilterValues")]
        [Validation(Required=false)]
        public string FilterValues { get; set; }

        /// <summary>
        /// <para>The array of logical query IDs to be executed. You can specify 1 to 50 items, and duplicates are not allowed. If this parameter is omitted, all queries in the target version are executed.</para>
        /// 
        /// <b>Example:</b>
        /// <para>[&quot;q_revenue_daily&quot;]</para>
        /// </summary>
        [NameInMap("QueryIds")]
        [Validation(Required=false)]
        public string QueryIdsShrink { get; set; }

        /// <summary>
        /// <para>Specifies whether to reuse pinned successful results that have identical inputs. Default value: <c>false</c>. If this parameter is set to <c>true</c> and a reuse hit occurs, the corresponding item returns <c>Status: &quot;REUSED&quot;</c>. Only pinned results are reused, and unpinned executions are not reused. The <c>READ</c> role does not reuse author results.</para>
        /// 
        /// <b>Example:</b>
        /// <para>false</para>
        /// </summary>
        [NameInMap("ReuseSucceededResults")]
        [Validation(Required=false)]
        public bool? ReuseSucceededResults { get; set; }

    }

}
