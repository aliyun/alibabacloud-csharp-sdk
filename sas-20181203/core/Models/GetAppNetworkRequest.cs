// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Sas20181203.Models
{
    public class GetAppNetworkRequest : TeaModel {
        /// <summary>
        /// <para>The ID of the container cluster to query.</para>
        /// <remarks>
        /// <para>You can call the <a href="~~DescribeGroupedContainerInstances~~">DescribeGroupedContainerInstances</a> operation to obtain this parameter.
        /// This parameter is required. If it is not provided, the API returns HTTP 400 with error code -101.</para>
        /// </remarks>
        /// 
        /// <b>Example:</b>
        /// <para>cf77xxx</para>
        /// </summary>
        [NameInMap("ClusterId")]
        [Validation(Required=false)]
        public string ClusterId { get; set; }

        /// <summary>
        /// <para>The timestamp of the end time. Unit: milliseconds.</para>
        /// <remarks>
        /// <para>Both <b>StartTime</b> and <b>EndTime</b> are required. <b>StartTime</b> must be earlier than <b>EndTime</b>, and the interval between them cannot exceed 7 days. If either parameter is missing or the requirements are not met, the API returns HTTP 400 with error code -101.</para>
        /// </remarks>
        /// 
        /// <b>Example:</b>
        /// <para>1650470399999</para>
        /// </summary>
        [NameInMap("EndTime")]
        [Validation(Required=false)]
        public long? EndTime { get; set; }

        /// <summary>
        /// <para>The ID of the resource folder member accounts (Alibaba Cloud account).</para>
        /// <remarks>
        /// <para>You can invoke the <a href="~~DescribeMonitorAccounts~~">DescribeMonitorAccounts</a> operation to obtain this parameter.</para>
        /// </remarks>
        /// 
        /// <b>Example:</b>
        /// <para>127608589417****</para>
        /// </summary>
        [NameInMap("ResourceDirectoryAccountId")]
        [Validation(Required=false)]
        public long? ResourceDirectoryAccountId { get; set; }

        /// <summary>
        /// <para>The timestamp of the start time. Unit: milliseconds.</para>
        /// <remarks>
        /// <para>Both <b>StartTime</b> and <b>EndTime</b> are required. <b>StartTime</b> must be earlier than <b>EndTime</b>, and the interval between them cannot exceed 7 days. If either parameter is missing or the requirements are not met, the API returns HTTP 400 with error code -101.</para>
        /// </remarks>
        /// 
        /// <b>Example:</b>
        /// <para>1649260800000</para>
        /// </summary>
        [NameInMap("StartTime")]
        [Validation(Required=false)]
        public long? StartTime { get; set; }

    }

}
