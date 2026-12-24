// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Sophonsoar20220728.Models
{
    public class DescribePlaybooksRequest : TeaModel {
        /// <summary>
        /// <para>The enabled status of the playbook. Valid values:</para>
        /// <list type="bullet">
        /// <item><description><b>1</b>: The playbook is enabled.</description></item>
        /// <item><description><b>0</b>: The playbook is disabled.</description></item>
        /// </list>
        /// 
        /// <b>Example:</b>
        /// <para>1</para>
        /// </summary>
        [NameInMap("Active")]
        [Validation(Required=false)]
        public int? Active { get; set; }

        /// <summary>
        /// <para>The end time of the query. The value is a 13-digit timestamp.</para>
        /// 
        /// <b>Example:</b>
        /// <para>1683858064361</para>
        /// </summary>
        [NameInMap("EndMillis")]
        [Validation(Required=false)]
        public long? EndMillis { get; set; }

        /// <summary>
        /// <para>The language of the request and response. Default value: <b>zh</b>. Valid values:</para>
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
        /// <item><description><b>desc</b>: Descending order.</description></item>
        /// <item><description><b>asc</b>: Ascending order.</description></item>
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
        /// <item><description><b>preset</b>: Preset playbook.</description></item>
        /// <item><description><b>user</b>: Custom playbook.</description></item>
        /// </list>
        /// 
        /// <b>Example:</b>
        /// <para>user</para>
        /// </summary>
        [NameInMap("OwnType")]
        [Validation(Required=false)]
        public string OwnType { get; set; }

        /// <summary>
        /// <para>The page number of the page to return. Default value: 1.</para>
        /// 
        /// <b>Example:</b>
        /// <para>1</para>
        /// </summary>
        [NameInMap("PageNumber")]
        [Validation(Required=false)]
        public long? PageNumber { get; set; }

        /// <summary>
        /// <para>The maximum number of entries to return per page during paging in a paged query. Default value: 20. If this parameter is left empty, 10 entries are returned by default.</para>
        /// <remarks>
        /// <para>Do not leave this parameter empty.</para>
        /// </remarks>
        /// 
        /// <b>Example:</b>
        /// <para>10</para>
        /// </summary>
        [NameInMap("PageSize")]
        [Validation(Required=false)]
        public int? PageSize { get; set; }

        /// <summary>
        /// <para>The trigger method of the playbook. By default, all trigger methods are queried. Valid values:</para>
        /// <list type="bullet">
        /// <item><description><b>template-incident</b>: Security event.</description></item>
        /// <item><description><b>template-ip</b>: IP entity.</description></item>
        /// <item><description><b>template-file</b>: File entity.</description></item>
        /// <item><description><b>template-process</b>: Process entity.</description></item>
        /// <item><description><b>template-alert</b>: Security alert.</description></item>
        /// <item><description><b>template-domain</b>: Domain name entity.</description></item>
        /// <item><description><b>template-container</b>: Container entity.</description></item>
        /// <item><description><b>template-host</b>: Host entity.</description></item>
        /// <item><description><b>template-custom</b>: Custom.</description></item>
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
        /// <para>The UUIDs of the playbooks. You can specify up to 100 UUIDs. Separate multiple UUIDs with commas (,).</para>
        /// 
        /// <b>Example:</b>
        /// <para>8baa6cff-319e-4ede-97bc-1xxxxxx,8rrt6cff-319e-4ede-97bc-1xxxxxx</para>
        /// </summary>
        [NameInMap("PlaybookUuids")]
        [Validation(Required=false)]
        public string PlaybookUuids { get; set; }

        /// <summary>
        /// <para>The sorting criterion. Default value: <b>1</b>. Valid values:</para>
        /// <list type="bullet">
        /// <item><description><b>1</b>: Last modification time.</description></item>
        /// <item><description><b>2</b>: Last execution time.</description></item>
        /// </list>
        /// 
        /// <b>Example:</b>
        /// <para>1</para>
        /// </summary>
        [NameInMap("Sort")]
        [Validation(Required=false)]
        public int? Sort { get; set; }

        /// <summary>
        /// <para>The start time of the query. The value is a 13-digit timestamp.</para>
        /// 
        /// <b>Example:</b>
        /// <para>1683526277415</para>
        /// </summary>
        [NameInMap("StartMillis")]
        [Validation(Required=false)]
        public long? StartMillis { get; set; }

    }

}
