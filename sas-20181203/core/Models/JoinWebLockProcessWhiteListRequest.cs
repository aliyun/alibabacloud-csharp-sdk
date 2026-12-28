// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Sas20181203.Models
{
    public class JoinWebLockProcessWhiteListRequest : TeaModel {
        /// <summary>
        /// <para>The list of process paths.</para>
        /// <para>This parameter is required. If it is not provided, the service returns HTTP 400, error code -101, and the error message &quot;illegal parameter, param is processPath&quot;.</para>
        /// <para>Note: The required flag in the schema is set to false, which is inconsistent with the actual behavior. You must provide this parameter when you call the operation.</para>
        /// </summary>
        [NameInMap("ProcessPaths")]
        [Validation(Required=false)]
        public List<string> ProcessPaths { get; set; }

        /// <summary>
        /// <para>The ID of the member accounts in the resource folder (Alibaba Cloud account).</para>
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
        /// <para>The UUIDs of the servers to be added to the tamper-proofing process whitelist. Separate multiple UUIDs with commas (,).</para>
        /// <para>This parameter is required. If it is not provided, the service returns HTTP 400, error code -101, and the error message &quot;illegal parameter, param is uuids&quot;.</para>
        /// <para>Note: The required flag in the schema is set to false, which is inconsistent with the actual behavior. You must provide this parameter when you call the operation.</para>
        /// 
        /// <b>Example:</b>
        /// <para>0c1714dc-f7a3-4265-8364-7aa3fce8****,1cc45e7d-7698-4b2c-89d8-e8cba407****</para>
        /// </summary>
        [NameInMap("Uuids")]
        [Validation(Required=false)]
        public string Uuids { get; set; }

    }

}
