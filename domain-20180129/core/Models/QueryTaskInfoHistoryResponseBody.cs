// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Domain20180129.Models
{
    public class QueryTaskInfoHistoryResponseBody : TeaModel {
        /// <summary>
        /// <para>The cursor of the current page.</para>
        /// </summary>
        [NameInMap("CurrentPageCursor")]
        [Validation(Required=false)]
        public QueryTaskInfoHistoryResponseBodyCurrentPageCursor CurrentPageCursor { get; set; }
        public class QueryTaskInfoHistoryResponseBodyCurrentPageCursor : TeaModel {
            /// <summary>
            /// <para>The IP address of the user when the task was submitted.</para>
            /// 
            /// <b>Example:</b>
            /// <para>127.0.0.1</para>
            /// </summary>
            [NameInMap("Clientip")]
            [Validation(Required=false)]
            public string Clientip { get; set; }

            /// <summary>
            /// <para>The time when the task was created. The time format is determined by the site and the Lang parameter. For the Chinese site, the format is yyyy-MM-dd HH:mm:ss in the default time zone of the service runtime. For the international site, if Lang is set to zh, the format is yyyy-MM-dd HH:mm:ss (UTC). If Lang is set to en or other values, the format is MMM dd, yyyy HH:mm:ss (UTC).</para>
            /// 
            /// <b>Example:</b>
            /// <para>2017-11-01 17:22:51</para>
            /// </summary>
            [NameInMap("CreateTime")]
            [Validation(Required=false)]
            public string CreateTime { get; set; }

            /// <summary>
            /// <para>The timestamp when the task was created.</para>
            /// 
            /// <b>Example:</b>
            /// <para>1509528171000</para>
            /// </summary>
            [NameInMap("CreateTimeLong")]
            [Validation(Required=false)]
            public long? CreateTimeLong { get; set; }

            /// <summary>
            /// <para>The task number.</para>
            /// 
            /// <b>Example:</b>
            /// <para>aa634d3f-927e-4d17-9d2c-test</para>
            /// </summary>
            [NameInMap("TaskNo")]
            [Validation(Required=false)]
            public string TaskNo { get; set; }

            /// <summary>
            /// <para>The number of domain names included in the task.</para>
            /// 
            /// <b>Example:</b>
            /// <para>1</para>
            /// </summary>
            [NameInMap("TaskNum")]
            [Validation(Required=false)]
            public int? TaskNum { get; set; }

            /// <summary>
            /// <para>The task status. Valid values:</para>
            /// <list type="bullet">
            /// <item><description><b>WAITING_EXECUTE</b>: Pending.</description></item>
            /// <item><description><b>EXECUTING</b>: In progress.</description></item>
            /// <item><description><b>COMPLETE</b>: Completed.</description></item>
            /// </list>
            /// 
            /// <b>Example:</b>
            /// <para>COMPLETE</para>
            /// </summary>
            [NameInMap("TaskStatus")]
            [Validation(Required=false)]
            public string TaskStatus { get; set; }

            /// <summary>
            /// <para>The task status code. Valid values:</para>
            /// <list type="bullet">
            /// <item><description><b>1</b>: Pending.</description></item>
            /// <item><description><b>2</b>: In progress.</description></item>
            /// <item><description><b>3</b>: Completed.</description></item>
            /// </list>
            /// 
            /// <b>Example:</b>
            /// <para>3</para>
            /// </summary>
            [NameInMap("TaskStatusCode")]
            [Validation(Required=false)]
            public int? TaskStatusCode { get; set; }

            /// <summary>
            /// <para>The node type. Valid values:</para>
            /// <list type="bullet">
            /// <item><description><b>CHG_HOLDER</b>: Modifies registrant information.</description></item>
            /// <item><description><b>CHG_DNS</b>: Modifies DNS settings.</description></item>
            /// <item><description><b>SET_WHOIS_PROTECT</b>: Enables privacy protection.</description></item>
            /// <item><description><b>UPDATE_ADMIN_CONTACT</b>: Modifies administrator contact information.</description></item>
            /// <item><description><b>UPDATE_BILLING_CONTACT</b>: Modifies billing contact information.</description></item>
            /// <item><description><b>UPDATE_TECH_CONTACT</b>: Modifies technical contact information.</description></item>
            /// <item><description><b>SET_UPDATE_PROHIBITED</b>: Enables the domain name security lock.</description></item>
            /// <item><description><b>SET_TRANSFER_PROHIBITED</b>: Enables the lock to transfer a domain name to another Alibaba Cloud account.</description></item>
            /// <item><description><b>ORDER_ACTIVATE</b>: Creates a registration order.</description></item>
            /// <item><description><b>ORDER_RENEW</b>: Creates a renewal order.</description></item>
            /// <item><description><b>ORDER_REDEEM</b>: Creates a redemption order.</description></item>
            /// <item><description><b>CREATE_DNSHOST</b>: Creates a DNS host.</description></item>
            /// <item><description><b>UPDATE_DNSHOST</b>: Updates a DNS host.</description></item>
            /// <item><description><b>UPDATE_REGISTRANT_CONTACT</b>: Modifies registrant contact information.</description></item>
            /// <item><description><b>DELETE_DOMAIN</b>: Deletes a domain name.</description></item>
            /// <item><description><b>SYNC_DNSHOST</b>: DNS host synchronization.</description></item>
            /// </list>
            /// 
            /// <b>Example:</b>
            /// <para>CHG_DNS</para>
            /// </summary>
            [NameInMap("TaskType")]
            [Validation(Required=false)]
            public string TaskType { get; set; }

            /// <summary>
            /// <para>The description of the task type.</para>
            /// 
            /// <b>Example:</b>
            /// <para>Modify DNS</para>
            /// </summary>
            [NameInMap("TaskTypeDescription")]
            [Validation(Required=false)]
            public string TaskTypeDescription { get; set; }

        }

        /// <summary>
        /// <para>The cursor of the next page.</para>
        /// </summary>
        [NameInMap("NextPageCursor")]
        [Validation(Required=false)]
        public QueryTaskInfoHistoryResponseBodyNextPageCursor NextPageCursor { get; set; }
        public class QueryTaskInfoHistoryResponseBodyNextPageCursor : TeaModel {
            /// <summary>
            /// <para>The IP address of the user when the task was submitted.</para>
            /// 
            /// <b>Example:</b>
            /// <para>127.0.0.1</para>
            /// </summary>
            [NameInMap("Clientip")]
            [Validation(Required=false)]
            public string Clientip { get; set; }

            /// <summary>
            /// <para>The time when the task was created. The time format is determined by the site and the Lang parameter. For the Chinese site, the format is yyyy-MM-dd HH:mm:ss in the default time zone of the service runtime. For the international site, if Lang is set to zh, the format is yyyy-MM-dd HH:mm:ss (UTC). If Lang is set to en or other values, the format is MMM dd, yyyy HH:mm:ss (UTC).</para>
            /// 
            /// <b>Example:</b>
            /// <para>2017-10-27 13:07:07</para>
            /// </summary>
            [NameInMap("CreateTime")]
            [Validation(Required=false)]
            public string CreateTime { get; set; }

            /// <summary>
            /// <para>The time when the task was created.</para>
            /// 
            /// <b>Example:</b>
            /// <para>1509080827000</para>
            /// </summary>
            [NameInMap("CreateTimeLong")]
            [Validation(Required=false)]
            public long? CreateTimeLong { get; set; }

            /// <summary>
            /// <para>The task number.</para>
            /// 
            /// <b>Example:</b>
            /// <para>8f112aa1-98be-48c3-82f8-test</para>
            /// </summary>
            [NameInMap("TaskNo")]
            [Validation(Required=false)]
            public string TaskNo { get; set; }

            /// <summary>
            /// <para>The number of domain names included in the task.</para>
            /// 
            /// <b>Example:</b>
            /// <para>15</para>
            /// </summary>
            [NameInMap("TaskNum")]
            [Validation(Required=false)]
            public int? TaskNum { get; set; }

            /// <summary>
            /// <para>The task status. Valid values:</para>
            /// <list type="bullet">
            /// <item><description><b>WAITING_EXECUTE</b>: Pending.</description></item>
            /// <item><description><b>EXECUTING</b>: In progress.</description></item>
            /// <item><description><b>COMPLETE</b>: Completed.</description></item>
            /// </list>
            /// 
            /// <b>Example:</b>
            /// <para>COMPLETE</para>
            /// </summary>
            [NameInMap("TaskStatus")]
            [Validation(Required=false)]
            public string TaskStatus { get; set; }

            /// <summary>
            /// <para>The task status code. Valid values:</para>
            /// <list type="bullet">
            /// <item><description><b>1</b>: Pending.</description></item>
            /// <item><description><b>2</b>: In progress.</description></item>
            /// <item><description><b>3</b>: Completed.</description></item>
            /// </list>
            /// 
            /// <b>Example:</b>
            /// <para>3</para>
            /// </summary>
            [NameInMap("TaskStatusCode")]
            [Validation(Required=false)]
            public int? TaskStatusCode { get; set; }

            /// <summary>
            /// <para>The node type. Valid values:</para>
            /// <list type="bullet">
            /// <item><description><b>CHG_HOLDER</b>: Modifies registrant information.</description></item>
            /// <item><description><b>CHG_DNS</b>: Modifies DNS settings.</description></item>
            /// <item><description><b>SET_WHOIS_PROTECT</b>: Enables privacy protection.</description></item>
            /// <item><description><b>UPDATE_ADMIN_CONTACT</b>: Modifies administrator contact information.</description></item>
            /// <item><description><b>UPDATE_BILLING_CONTACT</b>: Modifies billing contact information.</description></item>
            /// <item><description><b>UPDATE_TECH_CONTACT</b>: Modifies technical contact information.</description></item>
            /// <item><description><b>SET_UPDATE_PROHIBITED</b>: Enables the domain name security lock.</description></item>
            /// <item><description><b>SET_TRANSFER_PROHIBITED</b>: Enables the lock to transfer a domain name to another Alibaba Cloud account.</description></item>
            /// <item><description><b>ORDER_ACTIVATE</b>: Creates a registration order.</description></item>
            /// <item><description><b>ORDER_RENEW</b>: Creates a renewal order.</description></item>
            /// <item><description><b>ORDER_REDEEM</b>: Creates a redemption order.</description></item>
            /// <item><description><b>CREATE_DNSHOST</b>: Creates a DNS host.</description></item>
            /// <item><description><b>UPDATE_DNSHOST</b>: Updates a DNS host.</description></item>
            /// <item><description><b>UPDATE_REGISTRANT_CONTACT</b>: Modifies registrant contact information.</description></item>
            /// <item><description><b>DELETE_DOMAIN</b>: Deletes a domain name.</description></item>
            /// <item><description><b>SYNC_DNSHOST</b>: DNS host synchronization.</description></item>
            /// </list>
            /// 
            /// <b>Example:</b>
            /// <para>CHG_DNS</para>
            /// </summary>
            [NameInMap("TaskType")]
            [Validation(Required=false)]
            public string TaskType { get; set; }

            /// <summary>
            /// <para>The description of the task type.</para>
            /// 
            /// <b>Example:</b>
            /// <para>Modify DNS</para>
            /// </summary>
            [NameInMap("TaskTypeDescription")]
            [Validation(Required=false)]
            public string TaskTypeDescription { get; set; }

        }

        /// <summary>
        /// <para>The task information.</para>
        /// </summary>
        [NameInMap("Objects")]
        [Validation(Required=false)]
        public List<QueryTaskInfoHistoryResponseBodyObjects> Objects { get; set; }
        public class QueryTaskInfoHistoryResponseBodyObjects : TeaModel {
            /// <summary>
            /// <para>The IP address of the user when the task was submitted.</para>
            /// 
            /// <b>Example:</b>
            /// <para>127.0.0.1</para>
            /// </summary>
            [NameInMap("Clientip")]
            [Validation(Required=false)]
            public string Clientip { get; set; }

            /// <summary>
            /// <para>The time when the task was created. The time format is determined by the site and the Lang parameter. For the Chinese site, the format is yyyy-MM-dd HH:mm:ss in the default time zone of the service runtime. For the international site, if Lang is set to zh, the format is yyyy-MM-dd HH:mm:ss (UTC). If Lang is set to en or other values, the format is MMM dd, yyyy HH:mm:ss (UTC).</para>
            /// 
            /// <b>Example:</b>
            /// <para>2017-11-01 17:22:51</para>
            /// </summary>
            [NameInMap("CreateTime")]
            [Validation(Required=false)]
            public string CreateTime { get; set; }

            /// <summary>
            /// <para>The time when the task was created.</para>
            /// 
            /// <b>Example:</b>
            /// <para>1509528171000</para>
            /// </summary>
            [NameInMap("CreateTimeLong")]
            [Validation(Required=false)]
            public long? CreateTimeLong { get; set; }

            /// <summary>
            /// <para>The task number.</para>
            /// 
            /// <b>Example:</b>
            /// <para>aa634d3f-927e-4d17-9d2c-test</para>
            /// </summary>
            [NameInMap("TaskNo")]
            [Validation(Required=false)]
            public string TaskNo { get; set; }

            /// <summary>
            /// <para>The number of domain names included in the task.</para>
            /// 
            /// <b>Example:</b>
            /// <para>1</para>
            /// </summary>
            [NameInMap("TaskNum")]
            [Validation(Required=false)]
            public int? TaskNum { get; set; }

            /// <summary>
            /// <para>The task status. Valid values:</para>
            /// <list type="bullet">
            /// <item><description><b>WAITING_EXECUTE</b>: Pending.</description></item>
            /// <item><description><b>EXECUTING</b>: In progress.</description></item>
            /// <item><description><b>COMPLETE</b>: Completed.</description></item>
            /// </list>
            /// 
            /// <b>Example:</b>
            /// <para>COMPLETE</para>
            /// </summary>
            [NameInMap("TaskStatus")]
            [Validation(Required=false)]
            public string TaskStatus { get; set; }

            /// <summary>
            /// <para>The task status code. Valid values:</para>
            /// <list type="bullet">
            /// <item><description><b>1</b>: Pending.</description></item>
            /// <item><description><b>2</b>: In progress.</description></item>
            /// <item><description><b>3</b>: Completed.</description></item>
            /// </list>
            /// 
            /// <b>Example:</b>
            /// <para>3</para>
            /// </summary>
            [NameInMap("TaskStatusCode")]
            [Validation(Required=false)]
            public int? TaskStatusCode { get; set; }

            /// <summary>
            /// <para>The node type. Valid values:</para>
            /// <list type="bullet">
            /// <item><description><b>CHG_HOLDER</b>: Modifies registrant information.</description></item>
            /// <item><description><b>CHG_DNS</b>: Modifies DNS settings.</description></item>
            /// <item><description><b>SET_WHOIS_PROTECT</b>: Enables privacy protection.</description></item>
            /// <item><description><b>UPDATE_ADMIN_CONTACT</b>: Modifies administrator contact information.</description></item>
            /// <item><description><b>UPDATE_BILLING_CONTACT</b>: Modifies billing contact information.</description></item>
            /// <item><description><b>UPDATE_TECH_CONTACT</b>: Modifies technical contact information.</description></item>
            /// <item><description><b>SET_UPDATE_PROHIBITED</b>: Enables the domain name security lock.</description></item>
            /// <item><description><b>SET_TRANSFER_PROHIBITED</b>: Enables the lock to transfer a domain name to another Alibaba Cloud account.</description></item>
            /// <item><description><b>ORDER_ACTIVATE</b>: Creates a registration order.</description></item>
            /// <item><description><b>ORDER_RENEW</b>: Creates a renewal order.</description></item>
            /// <item><description><b>ORDER_REDEEM</b>: Creates a redemption order.</description></item>
            /// <item><description><b>CREATE_DNSHOST</b>: Creates a DNS host.</description></item>
            /// <item><description><b>UPDATE_DNSHOST</b>: Updates a DNS host.</description></item>
            /// <item><description><b>UPDATE_REGISTRANT_CONTACT</b>: Modifies registrant contact information.</description></item>
            /// <item><description><b>DELETE_DOMAIN</b>: Deletes a domain name.</description></item>
            /// <item><description><b>SYNC_DNSHOST</b>: DNS host synchronization.</description></item>
            /// </list>
            /// 
            /// <b>Example:</b>
            /// <para>CHG_DNS</para>
            /// </summary>
            [NameInMap("TaskType")]
            [Validation(Required=false)]
            public string TaskType { get; set; }

            /// <summary>
            /// <para>The description of the task type.</para>
            /// 
            /// <b>Example:</b>
            /// <para>Modify DNS</para>
            /// </summary>
            [NameInMap("TaskTypeDescription")]
            [Validation(Required=false)]
            public string TaskTypeDescription { get; set; }

        }

        /// <summary>
        /// <para>The number of entries per page.</para>
        /// 
        /// <b>Example:</b>
        /// <para>2</para>
        /// </summary>
        [NameInMap("PageSize")]
        [Validation(Required=false)]
        public int? PageSize { get; set; }

        /// <summary>
        /// <para>The cursor of the previous page.</para>
        /// </summary>
        [NameInMap("PrePageCursor")]
        [Validation(Required=false)]
        public QueryTaskInfoHistoryResponseBodyPrePageCursor PrePageCursor { get; set; }
        public class QueryTaskInfoHistoryResponseBodyPrePageCursor : TeaModel {
            /// <summary>
            /// <para>The IP address of the user when the task was submitted.</para>
            /// 
            /// <b>Example:</b>
            /// <para>127.0.0.1</para>
            /// </summary>
            [NameInMap("Clientip")]
            [Validation(Required=false)]
            public string Clientip { get; set; }

            /// <summary>
            /// <para>The time when the task was created. The time format is determined by the site and the Lang parameter. For the Chinese site, the format is yyyy-MM-dd HH:mm:ss in the default time zone of the service runtime. For the international site, if Lang is set to zh, the format is yyyy-MM-dd HH:mm:ss (UTC). If Lang is set to en or other values, the format is MMM dd, yyyy HH:mm:ss (UTC).</para>
            /// 
            /// <b>Example:</b>
            /// <para>2017-11-01 17:19:47</para>
            /// </summary>
            [NameInMap("CreateTime")]
            [Validation(Required=false)]
            public string CreateTime { get; set; }

            /// <summary>
            /// <para>The time when the task was created.</para>
            /// 
            /// <b>Example:</b>
            /// <para>1509527987000</para>
            /// </summary>
            [NameInMap("CreateTimeLong")]
            [Validation(Required=false)]
            public long? CreateTimeLong { get; set; }

            /// <summary>
            /// <para>The task number.</para>
            /// 
            /// <b>Example:</b>
            /// <para>f9baa3d5-33b9-4c81-8847-test</para>
            /// </summary>
            [NameInMap("TaskNo")]
            [Validation(Required=false)]
            public string TaskNo { get; set; }

            /// <summary>
            /// <para>The number of domain names included in the task.</para>
            /// 
            /// <b>Example:</b>
            /// <para>15</para>
            /// </summary>
            [NameInMap("TaskNum")]
            [Validation(Required=false)]
            public int? TaskNum { get; set; }

            /// <summary>
            /// <para>The task status. Valid values:</para>
            /// <list type="bullet">
            /// <item><description><b>WAITING_EXECUTE</b>: Pending.</description></item>
            /// <item><description><b>EXECUTING</b>: In progress.</description></item>
            /// <item><description><b>COMPLETE</b>: Completed.</description></item>
            /// </list>
            /// 
            /// <b>Example:</b>
            /// <para>COMPLETE</para>
            /// </summary>
            [NameInMap("TaskStatus")]
            [Validation(Required=false)]
            public string TaskStatus { get; set; }

            /// <summary>
            /// <para>The task status code. Valid values:</para>
            /// <list type="bullet">
            /// <item><description><b>1</b>: Pending.</description></item>
            /// <item><description><b>2</b>: In progress.</description></item>
            /// <item><description><b>3</b>: Completed.</description></item>
            /// </list>
            /// 
            /// <b>Example:</b>
            /// <para>3</para>
            /// </summary>
            [NameInMap("TaskStatusCode")]
            [Validation(Required=false)]
            public int? TaskStatusCode { get; set; }

            /// <summary>
            /// <para>The node type. Valid values:</para>
            /// <list type="bullet">
            /// <item><description><b>CHG_HOLDER</b>: Modifies registrant information.</description></item>
            /// <item><description><b>CHG_DNS</b>: Modifies DNS settings.</description></item>
            /// <item><description><b>SET_WHOIS_PROTECT</b>: Enables privacy protection.</description></item>
            /// <item><description><b>UPDATE_ADMIN_CONTACT</b>: Modifies administrator contact information.</description></item>
            /// <item><description><b>UPDATE_BILLING_CONTACT</b>: Modifies billing contact information.</description></item>
            /// <item><description><b>UPDATE_TECH_CONTACT</b>: Modifies technical contact information.</description></item>
            /// <item><description><b>SET_UPDATE_PROHIBITED</b>: Enables the domain name security lock.</description></item>
            /// <item><description><b>SET_TRANSFER_PROHIBITED</b>: Enables the lock to transfer a domain name to another Alibaba Cloud account.</description></item>
            /// <item><description><b>ORDER_ACTIVATE</b>: Creates a registration order.</description></item>
            /// <item><description><b>ORDER_RENEW</b>: Creates a renewal order.</description></item>
            /// <item><description><b>ORDER_REDEEM</b>: Creates a redemption order.</description></item>
            /// <item><description><b>CREATE_DNSHOST</b>: Creates a DNS host.</description></item>
            /// <item><description><b>UPDATE_DNSHOST</b>: Updates a DNS host.</description></item>
            /// <item><description><b>UPDATE_REGISTRANT_CONTACT</b>: Modifies registrant contact information.</description></item>
            /// <item><description><b>DELETE_DOMAIN</b>: Deletes a domain name.</description></item>
            /// <item><description><b>SYNC_DNSHOST</b>: DNS host synchronization.</description></item>
            /// </list>
            /// 
            /// <b>Example:</b>
            /// <para>CHG_DNS</para>
            /// </summary>
            [NameInMap("TaskType")]
            [Validation(Required=false)]
            public string TaskType { get; set; }

            /// <summary>
            /// <para>The description of the task type.</para>
            /// 
            /// <b>Example:</b>
            /// <para>Modify DNS</para>
            /// </summary>
            [NameInMap("TaskTypeDescription")]
            [Validation(Required=false)]
            public string TaskTypeDescription { get; set; }

        }

        /// <summary>
        /// <para>The unique request ID.</para>
        /// 
        /// <b>Example:</b>
        /// <para>EB3FCCBA-CA1F-4D31-9F34-test</para>
        /// </summary>
        [NameInMap("RequestId")]
        [Validation(Required=false)]
        public string RequestId { get; set; }

    }

}
