// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Domain20180129.Models
{
    public class QueryServerLockResponseBody : TeaModel {
        /// <summary>
        /// <para>The domain name instance ID.</para>
        /// 
        /// <b>Example:</b>
        /// <para>S20190N1DAI4****</para>
        /// </summary>
        [NameInMap("DomainInstanceId")]
        [Validation(Required=false)]
        public string DomainInstanceId { get; set; }

        /// <summary>
        /// <para>The queried domain name.</para>
        /// 
        /// <b>Example:</b>
        /// <para>example.com</para>
        /// </summary>
        [NameInMap("DomainName")]
        [Validation(Required=false)]
        public string DomainName { get; set; }

        /// <summary>
        /// <para>The expiration time. The time format varies based on the site and the Lang parameter. For the Chinese site, the format is yyyy-MM-dd HH:mm:ss and the default time zone of the JVM runtime is used. For the international site, if Lang is set to zh, the format is yyyy-MM-dd HH:mm:ss (UTC). If Lang is set to en or other values, the format is MMM dd,yyyy HH:mm:ss (UTC).</para>
        /// 
        /// <b>Example:</b>
        /// <para>2030-07-10 17:37:36</para>
        /// </summary>
        [NameInMap("ExpireDate")]
        [Validation(Required=false)]
        public string ExpireDate { get; set; }

        /// <summary>
        /// <para>The creation time.</para>
        /// 
        /// <b>Example:</b>
        /// <para>2021-07-10 17:37:36</para>
        /// </summary>
        [NameInMap("GmtCreate")]
        [Validation(Required=false)]
        public string GmtCreate { get; set; }

        /// <summary>
        /// <para>The last modification time.</para>
        /// 
        /// <b>Example:</b>
        /// <para>2021-07-10 17:37:36</para>
        /// </summary>
        [NameInMap("GmtModified")]
        [Validation(Required=false)]
        public string GmtModified { get; set; }

        /// <summary>
        /// <para>The registry lock instance ID.</para>
        /// 
        /// <b>Example:</b>
        /// <para>S2021591IQ28****</para>
        /// </summary>
        [NameInMap("LockInstanceId")]
        [Validation(Required=false)]
        public string LockInstanceId { get; set; }

        /// <summary>
        /// <para>The ID of the lock product.</para>
        /// 
        /// <b>Example:</b>
        /// <para>1807**</para>
        /// </summary>
        [NameInMap("LockProductId")]
        [Validation(Required=false)]
        public string LockProductId { get; set; }

        /// <summary>
        /// <para>The request ID.</para>
        /// 
        /// <b>Example:</b>
        /// <para>9DFCF6F8-243C-****-8035-4B12FEFD7D48</para>
        /// </summary>
        [NameInMap("RequestId")]
        [Validation(Required=false)]
        public string RequestId { get; set; }

        /// <summary>
        /// <para>The status of the registry lock. Valid values:</para>
        /// <list type="bullet">
        /// <item><description>1: Not enabled</description></item>
        /// <item><description>2: Enabled</description></item>
        /// <item><description>3: Disabled</description></item>
        /// </list>
        /// 
        /// <b>Example:</b>
        /// <para>2</para>
        /// </summary>
        [NameInMap("ServerLockStatus")]
        [Validation(Required=false)]
        public int? ServerLockStatus { get; set; }

        /// <summary>
        /// <para>The time when the lock takes effect. The time format varies based on the site and the Lang parameter. For the Chinese site, the format is yyyy-MM-dd HH:mm:ss and the default time zone of the JVM runtime is used. For the international site, if Lang is set to zh, the format is yyyy-MM-dd HH:mm:ss (UTC). If Lang is set to en or other values, the format is MMM dd,yyyy HH:mm:ss (UTC).</para>
        /// 
        /// <b>Example:</b>
        /// <para>2021-07-10 17:37:36</para>
        /// </summary>
        [NameInMap("StartDate")]
        [Validation(Required=false)]
        public string StartDate { get; set; }

        /// <summary>
        /// <para>The user ID.</para>
        /// 
        /// <b>Example:</b>
        /// <para>121000000****</para>
        /// </summary>
        [NameInMap("UserId")]
        [Validation(Required=false)]
        public string UserId { get; set; }

    }

}
