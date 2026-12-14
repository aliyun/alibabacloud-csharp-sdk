// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Domain20180129.Models
{
    public class ListServerLockResponseBody : TeaModel {
        /// <summary>
        /// <para>The current page number of the domain name list.</para>
        /// 
        /// <b>Example:</b>
        /// <para>0</para>
        /// </summary>
        [NameInMap("CurrentPageNum")]
        [Validation(Required=false)]
        public int? CurrentPageNum { get; set; }

        /// <summary>
        /// <para>The domain name list.</para>
        /// </summary>
        [NameInMap("Data")]
        [Validation(Required=false)]
        public List<ListServerLockResponseBodyData> Data { get; set; }
        public class ListServerLockResponseBodyData : TeaModel {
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
            /// <para>The domain name that has valid registry lock information.</para>
            /// 
            /// <b>Example:</b>
            /// <para>example.com</para>
            /// </summary>
            [NameInMap("DomainName")]
            [Validation(Required=false)]
            public string DomainName { get; set; }

            /// <summary>
            /// <para>The expiration time. The time format varies based on the site and the Lang parameter. For the China site, the format is yyyy-MM-dd HH:mm:ss, and the default time zone of the service runtime is used. For the International site, if Lang is set to zh, the format is yyyy-MM-dd HH:mm:ss (UTC). If Lang is set to en or other values, the format is MMM dd,yyyy HH:mm:ss (UTC).</para>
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
            /// <para>2020-02-19 16:38:07</para>
            /// </summary>
            [NameInMap("GmtCreate")]
            [Validation(Required=false)]
            public string GmtCreate { get; set; }

            /// <summary>
            /// <para>The last modification time.</para>
            /// 
            /// <b>Example:</b>
            /// <para>2022-02-19 16:40:38</para>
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
            /// <para>The registry lock status. Valid values:</para>
            /// <list type="bullet">
            /// <item><description>1: Not enabled.</description></item>
            /// <item><description>2: Enabled.</description></item>
            /// <item><description>3: Disabled.</description></item>
            /// </list>
            /// 
            /// <b>Example:</b>
            /// <para>2</para>
            /// </summary>
            [NameInMap("ServerLockStatus")]
            [Validation(Required=false)]
            public string ServerLockStatus { get; set; }

            /// <summary>
            /// <para>The start time. The time format varies based on the site and the Lang parameter. For the China site, the format is yyyy-MM-dd HH:mm:ss, and the default time zone of the service runtime is used. For the International site, if Lang is set to zh, the format is yyyy-MM-dd HH:mm:ss (UTC). If Lang is set to en or other values, the format is MMM dd,yyyy HH:mm:ss (UTC).</para>
            /// 
            /// <b>Example:</b>
            /// <para>2021-07-10 17:37:36</para>
            /// </summary>
            [NameInMap("StartDate")]
            [Validation(Required=false)]
            public string StartDate { get; set; }

            /// <summary>
            /// <para>The ID of the Alibaba Cloud user.</para>
            /// 
            /// <b>Example:</b>
            /// <para>121000000****</para>
            /// </summary>
            [NameInMap("UserId")]
            [Validation(Required=false)]
            public string UserId { get; set; }

        }

        /// <summary>
        /// <para>Indicates whether a next page exists.</para>
        /// 
        /// <b>Example:</b>
        /// <para>false</para>
        /// </summary>
        [NameInMap("NextPage")]
        [Validation(Required=false)]
        public bool? NextPage { get; set; }

        /// <summary>
        /// <para>The number of entries per page.</para>
        /// 
        /// <b>Example:</b>
        /// <para>5</para>
        /// </summary>
        [NameInMap("PageSize")]
        [Validation(Required=false)]
        public int? PageSize { get; set; }

        /// <summary>
        /// <para>Indicates whether a previous page exists.</para>
        /// 
        /// <b>Example:</b>
        /// <para>false</para>
        /// </summary>
        [NameInMap("PrePage")]
        [Validation(Required=false)]
        public bool? PrePage { get; set; }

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
        /// <para>The total number of domain name records.</para>
        /// 
        /// <b>Example:</b>
        /// <para>2</para>
        /// </summary>
        [NameInMap("TotalItemNum")]
        [Validation(Required=false)]
        public int? TotalItemNum { get; set; }

        /// <summary>
        /// <para>The total number of pages in the domain name list.</para>
        /// 
        /// <b>Example:</b>
        /// <para>1</para>
        /// </summary>
        [NameInMap("TotalPageNum")]
        [Validation(Required=false)]
        public int? TotalPageNum { get; set; }

    }

}
