// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Sas20181203.Models
{
    public class DescribeUuidVulNumClassifyStatisticRequest : TeaModel {
        /// <summary>
        /// <para>Specifies whether to query the statistics of image vulnerabilities. Valid values:</para>
        /// <list type="bullet">
        /// <item><description>true: The Uuids parameter specifies image IDs.</description></item>
        /// <item><description>false: The Uuids parameter specifies server UUIDs.
        /// Default value: false.</description></item>
        /// </list>
        /// 
        /// <b>Example:</b>
        /// <para>true</para>
        /// </summary>
        [NameInMap("ImageVul")]
        [Validation(Required=false)]
        public bool? ImageVul { get; set; }

        /// <summary>
        /// <para>The ID of the member accounts in the resource folder, which is an Alibaba Cloud account.</para>
        /// <remarks>
        /// <para>You can invoke the <a href="~~DescribeMonitorAccounts~~">DescribeMonitorAccounts</a> operation to obtain the value of this parameter.</para>
        /// </remarks>
        /// 
        /// <b>Example:</b>
        /// <para>127608589417****</para>
        /// </summary>
        [NameInMap("ResourceDirectoryAccountId")]
        [Validation(Required=false)]
        public long? ResourceDirectoryAccountId { get; set; }

        /// <summary>
        /// <para>The unique identifiers of the assets. If ImageVul is set to false, specify the UUIDs of the servers. If ImageVul is set to true, specify the image IDs. Separate multiple values with commas (,).</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>391abd09184cbd3743d7f5ec125d****,
        /// e6aeb2a5b6004479398b0bcd1160****</para>
        /// </summary>
        [NameInMap("Uuids")]
        [Validation(Required=false)]
        public string Uuids { get; set; }

    }

}
