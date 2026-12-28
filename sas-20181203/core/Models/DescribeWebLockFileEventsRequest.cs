// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Sas20181203.Models
{
    public class DescribeWebLockFileEventsRequest : TeaModel {
        /// <summary>
        /// <para>The page number of the returned results. Default value: <b>1</b>.</para>
        /// 
        /// <b>Example:</b>
        /// <para>1</para>
        /// </summary>
        [NameInMap("CurrentPage")]
        [Validation(Required=false)]
        public int? CurrentPage { get; set; }

        /// <summary>
        /// <para>Specifies whether the web tamper-proofing events to query are handled. Valid values:</para>
        /// <list type="bullet">
        /// <item><description><b>n</b>: unhandled</description></item>
        /// <item><description><b>y</b>: handled</description></item>
        /// </list>
        /// 
        /// <b>Example:</b>
        /// <para>n</para>
        /// </summary>
        [NameInMap("Dealed")]
        [Validation(Required=false)]
        public string Dealed { get; set; }

        /// <summary>
        /// <para>The number of tamper-proofing events to return per page in a paged query. Default value: <b>10</b>, which indicates that 10 check results are displayed per page during paging.</para>
        /// 
        /// <b>Example:</b>
        /// <para>20</para>
        /// </summary>
        [NameInMap("PageSize")]
        [Validation(Required=false)]
        public int? PageSize { get; set; }

        /// <summary>
        /// <para>The process name.</para>
        /// 
        /// <b>Example:</b>
        /// <para>sys_create</para>
        /// </summary>
        [NameInMap("ProcessName")]
        [Validation(Required=false)]
        public string ProcessName { get; set; }

        /// <summary>
        /// <para>The asset name.</para>
        /// <remarks>
        /// <para>Call the <a href="~~DescribeCloudCenterInstances~~">DescribeCloudCenterInstances</a> operation to query the asset name.</para>
        /// </remarks>
        /// 
        /// <b>Example:</b>
        /// <para>test-ecs</para>
        /// </summary>
        [NameInMap("Remark")]
        [Validation(Required=false)]
        public string Remark { get; set; }

        /// <summary>
        /// <para>The ID of the member accounts in the resource directory folder (Alibaba Cloud account).</para>
        /// <remarks>
        /// <para>Invoke the <a href="~~DescribeMonitorAccounts~~">DescribeMonitorAccounts</a> operation to obtain this parameter.</para>
        /// </remarks>
        /// 
        /// <b>Example:</b>
        /// <para>127608589417****</para>
        /// </summary>
        [NameInMap("ResourceDirectoryAccountId")]
        [Validation(Required=false)]
        public long? ResourceDirectoryAccountId { get; set; }

        /// <summary>
        /// <para>The start timestamp of the query.</para>
        /// 
        /// <b>Example:</b>
        /// <para>1660649981419</para>
        /// </summary>
        [NameInMap("TsBegin")]
        [Validation(Required=false)]
        public long? TsBegin { get; set; }

        /// <summary>
        /// <para>The end timestamp of the query.</para>
        /// 
        /// <b>Example:</b>
        /// <para>1660649981419</para>
        /// </summary>
        [NameInMap("TsEnd")]
        [Validation(Required=false)]
        public long? TsEnd { get; set; }

    }

}
