// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Sas20181203.Models
{
    public class OperateWebLockFileEventsRequest : TeaModel {
        /// <summary>
        /// <para>Specifies whether to process all events. Valid values:</para>
        /// <list type="bullet">
        /// <item><description><b>1</b>: Yes.</description></item>
        /// <item><description><b>0</b>: No.</description></item>
        /// </list>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>1</para>
        /// </summary>
        [NameInMap("DealAll")]
        [Validation(Required=false)]
        public int? DealAll { get; set; }

        /// <summary>
        /// <para>The list of alert event IDs.</para>
        /// <para>This parameter is required.</para>
        /// </summary>
        [NameInMap("EventIds")]
        [Validation(Required=false)]
        public List<long?> EventIds { get; set; }

        /// <summary>
        /// <para>Specifies the processing method for the alert event. Valid values:</para>
        /// <list type="bullet">
        /// <item><description><b>mark_mis_info</b>: Marks the event as a false positive.</description></item>
        /// <item><description><b>rm_mark_mis_info</b>: Unmarks the false positive.</description></item>
        /// <item><description><b>offline_handled</b>: Indicates that the event is processed offline.</description></item>
        /// <item><description><b>whitelist</b>: Adds the event to the whitelist.</description></item>
        /// <item><description><b>rm_whitelist</b>: Removes the event from the whitelist.</description></item>
        /// </list>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>whitelist</para>
        /// </summary>
        [NameInMap("OperationCode")]
        [Validation(Required=false)]
        public string OperationCode { get; set; }

        /// <summary>
        /// <para>The ID of the Resource Directory member account (Alibaba Cloud account).</para>
        /// <remarks>
        /// <para>You can call the <a href="~~DescribeMonitorAccounts~~">DescribeMonitorAccounts</a> operation to obtain this parameter.</para>
        /// </remarks>
        /// 
        /// <b>Example:</b>
        /// <para>127608589417****</para>
        /// </summary>
        [NameInMap("ResourceDirectoryAccountId")]
        [Validation(Required=false)]
        public long? ResourceDirectoryAccountId { get; set; }

    }

}
