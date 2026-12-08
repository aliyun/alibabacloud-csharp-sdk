// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Sophonsoar20220728.Models
{
    public class DescribePlaybooksRequest : TeaModel {
        /// <summary>
        /// <para>The status of the playbook. Valid values:</para>
        /// <list type="bullet">
        /// <item><description><b>1</b>: Enabled.</description></item>
        /// <item><description><b>0</b>: Disabled.</description></item>
        /// </list>
        /// 
        /// <b>Example:</b>
        /// <para>1</para>
        /// </summary>
        [NameInMap("Active")]
        [Validation(Required=false)]
        public int? Active { get; set; }

        /// <summary>
        /// <para>The end time of the query. Format: 13-digit timestamp.</para>
        /// 
        /// <b>Example:</b>
        /// <para>1683858064361</para>
        /// </summary>
        [NameInMap("EndMillis")]
        [Validation(Required=false)]
        public long? EndMillis { get; set; }

        /// <summary>
        /// <para>The language type of the request and response. Default value: <b>zh</b>. Valid values:</para>
        /// <list type="bullet">
        /// <item><description><b>zh</b>: Chinese.</description></item>
        /// <item><description><b>en</b>: English.</description></item>
        /// </list>
        /// 
        /// <b>Example:</b>
        /// <para>zh</para>
        /// </summary>
        [NameInMap("Lang")]
        [Validation(Required=false)]
        public string Lang { get; set; }

        /// <summary>
        /// <para>The name of the playbook.</para>
        /// 
        /// <b>Example:</b>
        /// <para>demo_playbook</para>
        /// </summary>
        [NameInMap("Name")]
        [Validation(Required=false)]
        public string Name { get; set; }

        /// <summary>
        /// <para>The sort order. Default value: <b>desc</b>. Valid values:</para>
        /// <list type="bullet">
        /// <item><description><b>desc</b>: descending order.</description></item>
        /// <item><description><b>asc</b>: ascending order.</description></item>
        /// </list>
        /// 
        /// <b>Example:</b>
        /// <para>desc</para>
        /// </summary>
        [NameInMap("Order")]
        [Validation(Required=false)]
        public string Order { get; set; }

        /// <summary>
        /// <para>The type of the playbook. Valid values:</para>
        /// <list type="bullet">
        /// <item><description><b>preset</b>: predefined playbook.</description></item>
        /// <item><description><b>user</b>: custom playbook.</description></item>
        /// </list>
        /// 
        /// <b>Example:</b>
        /// <para>user</para>
        /// </summary>
        [NameInMap("OwnType")]
        [Validation(Required=false)]
        public string OwnType { get; set; }

        /// <summary>
        /// <para>The page number from which to start displaying query results. Default value: 1, which indicates that results are displayed starting from page 1.</para>
        /// 
        /// <b>Example:</b>
        /// <para>1</para>
        /// </summary>
        [NameInMap("PageNumber")]
        [Validation(Required=false)]
        public long? PageNumber { get; set; }

        /// <summary>
        /// <para>The maximum number of entries per page in a paginated query. The default number of entries per page is 20. If the PageSize parameter is left empty, 10 entries are returned by default.</para>
        /// <remarks>
        /// <para>Do not leave PageSize empty.</para>
        /// </remarks>
        /// 
        /// <b>Example:</b>
        /// <para>10</para>
        /// </summary>
        [NameInMap("PageSize")]
        [Validation(Required=false)]
        public int? PageSize { get; set; }

        /// <summary>
        /// <para>The playbook trigger type. Default value: <b>query all</b>. Valid values:</para>
        /// <list type="bullet">
        /// <item><description><b>template-incident</b>: security incident.</description></item>
        /// <item><description><b>template-ip</b>: IP entity.</description></item>
        /// <item><description><b>template-file</b>: file entity.</description></item>
        /// <item><description><b>template-process</b>: process entity.</description></item>
        /// <item><description><b>template-alert</b>: security alert.</description></item>
        /// <item><description><b>template-domain</b>: domain entity.</description></item>
        /// <item><description><b>template-container</b>: container entity.</description></item>
        /// <item><description><b>template-host</b>: host entity.</description></item>
        /// <item><description><b>template-custom</b>: custom.</description></item>
        /// </list>
        /// 
        /// <b>Example:</b>
        /// <para>template-alert</para>
        /// </summary>
        [NameInMap("ParamTypes")]
        [Validation(Required=false)]
        public string ParamTypes { get; set; }

        /// <summary>
        /// <para>The UUID of the playbook.</para>
        /// <remarks>
        /// <para>You can call the <a href="~~CreatePlaybook~~">CreatePlaybook</a> operation to obtain this parameter.</para>
        /// </remarks>
        /// 
        /// <b>Example:</b>
        /// <para>8baa6cff-319e-4ede-97bc-1xxxxxx</para>
        /// </summary>
        [NameInMap("PlaybookUuid")]
        [Validation(Required=false)]
        public string PlaybookUuid { get; set; }

        /// <summary>
        /// <para>The collection of playbook UUIDs. A maximum of 100 UUIDs are supported. Separate multiple UUIDs with commas (,).</para>
        /// 
        /// <b>Example:</b>
        /// <para>8baa6cff-319e-4ede-97bc-1xxxxxx,8rrt6cff-319e-4ede-97bc-1xxxxxx</para>
        /// </summary>
        [NameInMap("PlaybookUuids")]
        [Validation(Required=false)]
        public string PlaybookUuids { get; set; }

        /// <summary>
        /// <para>The sorting basis. Default value: <b>1</b>. Valid values:</para>
        /// <list type="bullet">
        /// <item><description><b>1</b>: last modified time.</description></item>
        /// <item><description><b>2</b>: last execution time.</description></item>
        /// </list>
        /// 
        /// <b>Example:</b>
        /// <para>1</para>
        /// </summary>
        [NameInMap("Sort")]
        [Validation(Required=false)]
        public int? Sort { get; set; }

        /// <summary>
        /// <para>The start time of the query. Format: 13-digit timestamp.</para>
        /// 
        /// <b>Example:</b>
        /// <para>1683526277415</para>
        /// </summary>
        [NameInMap("StartMillis")]
        [Validation(Required=false)]
        public long? StartMillis { get; set; }

    }

}
