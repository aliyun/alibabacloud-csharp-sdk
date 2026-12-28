// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Sas20181203.Models
{
    public class DescribeAffectedAssetsRequest : TeaModel {
        /// <summary>
        /// <para>The current page number.</para>
        /// 
        /// <b>Example:</b>
        /// <para>1</para>
        /// </summary>
        [NameInMap("Current")]
        [Validation(Required=false)]
        public string Current { get; set; }

        /// <summary>
        /// <para>The urgency levels. Separate multiple values with commas. Valid values:</para>
        /// <list type="bullet">
        /// <item><description>serious: Urgent.</description></item>
        /// <item><description>suspicious: Suspicious.</description></item>
        /// <item><description>remind: Reminder.</description></item>
        /// </list>
        /// 
        /// <b>Example:</b>
        /// <para>serious,suspicious,remind</para>
        /// </summary>
        [NameInMap("Levels")]
        [Validation(Required=false)]
        public string Levels { get; set; }

        /// <summary>
        /// <para>Specifies the maximum number of entries to return on each page for a paged query. Default value: 20. If this parameter is left empty, 20 entries are returned by default. Specify a value for this paging parameter.</para>
        /// 
        /// <b>Example:</b>
        /// <para>10</para>
        /// </summary>
        [NameInMap("PageSize")]
        [Validation(Required=false)]
        public string PageSize { get; set; }

        /// <summary>
        /// <para>The ID of the member accounts in the resource folder (Alibaba Cloud account). You can invoke the <a href="~~DescribeMonitorAccounts~~">DescribeMonitorAccounts</a> operation to obtain this parameter.</para>
        /// 
        /// <b>Example:</b>
        /// <para>127608589417****</para>
        /// </summary>
        [NameInMap("ResourceDirectoryAccountId")]
        [Validation(Required=false)]
        public long? ResourceDirectoryAccountId { get; set; }

    }

}
