// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Sas20181203.Models
{
    public class EnableBruteForceRecordRequest : TeaModel {
        /// <summary>
        /// <para>The IP address blocked to prevent brute-force attacks.</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>61.155.XX.XX</para>
        /// </summary>
        [NameInMap("BlockIp")]
        [Validation(Required=false)]
        public string BlockIp { get; set; }

        /// <summary>
        /// <para>The direction of the IP address blocked by the brute-force attacks blocking policy for the server. Valid values:</para>
        /// <list type="bullet">
        /// <item><description><b>in</b>: Inbound.</description></item>
        /// <item><description><b>out</b>: Outbound.</description></item>
        /// </list>
        /// 
        /// <b>Example:</b>
        /// <para>in</para>
        /// </summary>
        [NameInMap("Bound")]
        [Validation(Required=false)]
        public string Bound { get; set; }

        /// <summary>
        /// <para>The ID of the blocking record for brute-force attacks to be enabled.</para>
        /// <remarks>
        /// <para>This parameter must be the ID of a system-generated blocking record returned by <a href="~~DescribeBruteForceRecords~~">DescribeBruteForceRecords</a> and does not apply to custom blocking records returned by <a href="~~DescribeCustomBlockRecords~~">DescribeCustomBlockRecords</a>. For custom blocking records, use the <a href="~~EnableCustomBlockRecord~~">EnableCustomBlockRecord</a> operation.</para>
        /// </remarks>
        /// 
        /// <b>Example:</b>
        /// <para>116602XX</para>
        /// </summary>
        [NameInMap("Id")]
        [Validation(Required=false)]
        public long? Id { get; set; }

        /// <summary>
        /// <para>The port number.</para>
        /// 
        /// <b>Example:</b>
        /// <para>22/22</para>
        /// </summary>
        [NameInMap("Port")]
        [Validation(Required=false)]
        public string Port { get; set; }

        [NameInMap("ResourceDirectoryAccountId")]
        [Validation(Required=false)]
        public long? ResourceDirectoryAccountId { get; set; }

        [NameInMap("ResourceOwnerId")]
        [Validation(Required=false)]
        public long? ResourceOwnerId { get; set; }

        /// <summary>
        /// <para>The UUID of the server to which the brute-force attacks prevention rule applies.</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>71046acb-8bff-4c3b-9163-24deb007****</para>
        /// </summary>
        [NameInMap("Uuid")]
        [Validation(Required=false)]
        public string Uuid { get; set; }

    }

}
