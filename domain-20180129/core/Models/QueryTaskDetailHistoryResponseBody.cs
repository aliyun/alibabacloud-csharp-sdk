// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Domain20180129.Models
{
    public class QueryTaskDetailHistoryResponseBody : TeaModel {
        /// <summary>
        /// <para>The cursor of the current page.</para>
        /// </summary>
        [NameInMap("CurrentPageCursor")]
        [Validation(Required=false)]
        public QueryTaskDetailHistoryResponseBodyCurrentPageCursor CurrentPageCursor { get; set; }
        public class QueryTaskDetailHistoryResponseBodyCurrentPageCursor : TeaModel {
            /// <summary>
            /// <para>The time when the task was created. The time format varies based on the site and the Lang parameter: for the Chinese site, the format is yyyy-MM-dd HH:mm:ss and the default time zone of the JVM runtime is used; for the international site, if Lang is set to zh, the format is yyyy-MM-dd HH:mm:ss (UTC), and if Lang is set to en or other values, the format is MMM dd, yyyy HH:mm:ss (UTC).</para>
            /// 
            /// <b>Example:</b>
            /// <para>2019-07-30 00:00:00</para>
            /// </summary>
            [NameInMap("CreateTime")]
            [Validation(Required=false)]
            public string CreateTime { get; set; }

            /// <summary>
            /// <para>The domain name.</para>
            /// 
            /// <b>Example:</b>
            /// <para>example.com</para>
            /// </summary>
            [NameInMap("DomainName")]
            [Validation(Required=false)]
            public string DomainName { get; set; }

            /// <summary>
            /// <para>The execution result of the task.</para>
            /// 
            /// <b>Example:</b>
            /// <para>Execution succeeded</para>
            /// </summary>
            [NameInMap("ErrorMsg")]
            [Validation(Required=false)]
            public string ErrorMsg { get; set; }

            /// <summary>
            /// <para>The instance ID of the domain name.</para>
            /// 
            /// <b>Example:</b>
            /// <para>S1234456789</para>
            /// </summary>
            [NameInMap("InstanceId")]
            [Validation(Required=false)]
            public string InstanceId { get; set; }

            /// <summary>
            /// <para>The task detail ID.</para>
            /// 
            /// <b>Example:</b>
            /// <para>75addb07-28a3-450e-b5ec-2342</para>
            /// </summary>
            [NameInMap("TaskDetailNo")]
            [Validation(Required=false)]
            public string TaskDetailNo { get; set; }

            /// <summary>
            /// <para>The task ID.</para>
            /// 
            /// <b>Example:</b>
            /// <para>75addb07-28a3-450e-b5ec-test</para>
            /// </summary>
            [NameInMap("TaskNo")]
            [Validation(Required=false)]
            public string TaskNo { get; set; }

            /// <summary>
            /// <para>The task status. Valid values:</para>
            /// <list type="bullet">
            /// <item><description><b>WAITING_EXECUTE</b>: pending execution</description></item>
            /// <item><description><b>EXECUTING</b>: executing</description></item>
            /// <item><description><b>EXECUTE_SUCCESS</b>: succeeded</description></item>
            /// <item><description><b>EXECUTE_FAILURE</b>: failed</description></item>
            /// </list>
            /// 
            /// <b>Example:</b>
            /// <para>EXECUTE_SUCCESS</para>
            /// </summary>
            [NameInMap("TaskStatus")]
            [Validation(Required=false)]
            public string TaskStatus { get; set; }

            /// <summary>
            /// <para>The task status code. Valid values:</para>
            /// <list type="bullet">
            /// <item><description><b>0</b>: pending execution</description></item>
            /// <item><description><b>1</b>: executing</description></item>
            /// <item><description><b>2</b>: succeeded</description></item>
            /// <item><description><b>3</b>: failed</description></item>
            /// </list>
            /// 
            /// <b>Example:</b>
            /// <para>2</para>
            /// </summary>
            [NameInMap("TaskStatusCode")]
            [Validation(Required=false)]
            public int? TaskStatusCode { get; set; }

            /// <summary>
            /// <para>The node type. Valid values:</para>
            /// <list type="bullet">
            /// <item><description><b>CHG_HOLDER</b>: modify registrant information</description></item>
            /// <item><description><b>CHG_DNS</b>: modify DNS</description></item>
            /// <item><description><b>SET_WHOIS_PROTECT</b>: Settings for privacy protection</description></item>
            /// <item><description><b>UPDATE_ADMIN_CONTACT</b>: modify admin contact information</description></item>
            /// <item><description><b>UPDATE_BILLING_CONTACT</b>: modify billing contact information</description></item>
            /// <item><description><b>UPDATE_TECH_CONTACT</b>: modify tech contact information</description></item>
            /// <item><description><b>SET_UPDATE_PROHIBITED</b>: Settings for domain name security lock</description></item>
            /// <item><description><b>SET_TRANSFER_PROHIBITED</b>: Settings for the lock to transfer a domain name to another Alibaba Cloud account</description></item>
            /// <item><description><b>ORDER_ACTIVATE</b>: create registration order</description></item>
            /// <item><description><b>ORDER_RENEW</b>: create renewal order</description></item>
            /// <item><description><b>ORDER_REDEEM</b>: create redemption order</description></item>
            /// <item><description><b>CREATE_DNSHOST</b>: create DNS host</description></item>
            /// <item><description><b>UPDATE_DNSHOST</b>: update DNS host</description></item>
            /// <item><description><b>SYNC_DNSHOST</b>: DNS host synchronization</description></item>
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

            /// <summary>
            /// <para>The number of retries for the task detail.</para>
            /// 
            /// <b>Example:</b>
            /// <para>0</para>
            /// </summary>
            [NameInMap("TryCount")]
            [Validation(Required=false)]
            public int? TryCount { get; set; }

            /// <summary>
            /// <para>The time when the task detail was last executed. The time format varies based on the site and the Lang parameter: for the Chinese site, the format is yyyy-MM-dd HH:mm:ss and the default time zone of the JVM runtime is used; for the international site, if Lang is set to zh, the format is yyyy-MM-dd HH:mm:ss (UTC), and if Lang is set to en or other values, the format is MMM dd, yyyy HH:mm:ss (UTC).</para>
            /// 
            /// <b>Example:</b>
            /// <para>2019-07-30 00:00:00</para>
            /// </summary>
            [NameInMap("UpdateTime")]
            [Validation(Required=false)]
            public string UpdateTime { get; set; }

        }

        /// <summary>
        /// <para>The cursor of the next page.</para>
        /// </summary>
        [NameInMap("NextPageCursor")]
        [Validation(Required=false)]
        public QueryTaskDetailHistoryResponseBodyNextPageCursor NextPageCursor { get; set; }
        public class QueryTaskDetailHistoryResponseBodyNextPageCursor : TeaModel {
            /// <summary>
            /// <para>The time when the task was created. The time format varies based on the site and the Lang parameter: for the Chinese site, the format is yyyy-MM-dd HH:mm:ss and the default time zone of the JVM runtime is used; for the international site, if Lang is set to zh, the format is yyyy-MM-dd HH:mm:ss (UTC), and if Lang is set to en or other values, the format is MMM dd, yyyy HH:mm:ss (UTC).</para>
            /// 
            /// <b>Example:</b>
            /// <para>2019-07-30 00:00:00</para>
            /// </summary>
            [NameInMap("CreateTime")]
            [Validation(Required=false)]
            public string CreateTime { get; set; }

            /// <summary>
            /// <para>The domain name.</para>
            /// 
            /// <b>Example:</b>
            /// <para>example.com</para>
            /// </summary>
            [NameInMap("DomainName")]
            [Validation(Required=false)]
            public string DomainName { get; set; }

            /// <summary>
            /// <para>The execution result of the task.</para>
            /// 
            /// <b>Example:</b>
            /// <para>The domain name has an update prohibition lock</para>
            /// </summary>
            [NameInMap("ErrorMsg")]
            [Validation(Required=false)]
            public string ErrorMsg { get; set; }

            /// <summary>
            /// <para>The instance ID of the domain name.</para>
            /// 
            /// <b>Example:</b>
            /// <para>S1234567890</para>
            /// </summary>
            [NameInMap("InstanceId")]
            [Validation(Required=false)]
            public string InstanceId { get; set; }

            /// <summary>
            /// <para>The task detail ID.</para>
            /// 
            /// <b>Example:</b>
            /// <para>75addb07-28a3-450e-b5ec-2424</para>
            /// </summary>
            [NameInMap("TaskDetailNo")]
            [Validation(Required=false)]
            public string TaskDetailNo { get; set; }

            /// <summary>
            /// <para>The task ID.</para>
            /// 
            /// <b>Example:</b>
            /// <para>75addb07-28a3-450e-b5ec-test</para>
            /// </summary>
            [NameInMap("TaskNo")]
            [Validation(Required=false)]
            public string TaskNo { get; set; }

            /// <summary>
            /// <para>The task status. Valid values:</para>
            /// <list type="bullet">
            /// <item><description><b>WAITING_EXECUTE</b>: pending execution</description></item>
            /// <item><description><b>EXECUTING</b>: executing</description></item>
            /// <item><description><b>EXECUTE_SUCCESS</b>: succeeded</description></item>
            /// <item><description><b>EXECUTE_FAILURE</b>: failed</description></item>
            /// </list>
            /// 
            /// <b>Example:</b>
            /// <para>EXECUTE_FAILURE</para>
            /// </summary>
            [NameInMap("TaskStatus")]
            [Validation(Required=false)]
            public string TaskStatus { get; set; }

            /// <summary>
            /// <para>The task status code. Valid values:</para>
            /// <list type="bullet">
            /// <item><description><b>0</b>: pending execution</description></item>
            /// <item><description><b>1</b>: executing</description></item>
            /// <item><description><b>2</b>: succeeded</description></item>
            /// <item><description><b>3</b>: failed</description></item>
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
            /// <item><description><b>CHG_HOLDER</b>: modify registrant information</description></item>
            /// <item><description><b>CHG_DNS</b>: modify DNS</description></item>
            /// <item><description><b>SET_WHOIS_PROTECT</b>: Settings for privacy protection</description></item>
            /// <item><description><b>UPDATE_ADMIN_CONTACT</b>: modify admin contact information</description></item>
            /// <item><description><b>UPDATE_BILLING_CONTACT</b>: modify billing contact information</description></item>
            /// <item><description><b>UPDATE_TECH_CONTACT</b>: modify tech contact information</description></item>
            /// <item><description><b>SET_UPDATE_PROHIBITED</b>: Settings for domain name security lock</description></item>
            /// <item><description><b>SET_TRANSFER_PROHIBITED</b>: Settings for the lock to transfer a domain name to another Alibaba Cloud account</description></item>
            /// <item><description><b>ORDER_ACTIVATE</b>: create registration order</description></item>
            /// <item><description><b>ORDER_RENEW</b>: create renewal order</description></item>
            /// <item><description><b>ORDER_REDEEM</b>: create redemption order</description></item>
            /// <item><description><b>CREATE_DNSHOST</b>: create DNS host</description></item>
            /// <item><description><b>UPDATE_DNSHOST</b>: update DNS host</description></item>
            /// <item><description><b>SYNC_DNSHOST</b>: DNS host synchronization</description></item>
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

            /// <summary>
            /// <para>The number of retries for the task detail.</para>
            /// 
            /// <b>Example:</b>
            /// <para>5</para>
            /// </summary>
            [NameInMap("TryCount")]
            [Validation(Required=false)]
            public int? TryCount { get; set; }

            /// <summary>
            /// <para>The time when the task detail was last executed. The time format varies based on the site and the Lang parameter: for the Chinese site, the format is yyyy-MM-dd HH:mm:ss and the default time zone of the JVM runtime is used; for the international site, if Lang is set to zh, the format is yyyy-MM-dd HH:mm:ss (UTC), and if Lang is set to en or other values, the format is MMM dd, yyyy HH:mm:ss (UTC).</para>
            /// 
            /// <b>Example:</b>
            /// <para>2019-07-30 00:00:00</para>
            /// </summary>
            [NameInMap("UpdateTime")]
            [Validation(Required=false)]
            public string UpdateTime { get; set; }

        }

        /// <summary>
        /// <para>The task detail information.</para>
        /// </summary>
        [NameInMap("Objects")]
        [Validation(Required=false)]
        public List<QueryTaskDetailHistoryResponseBodyObjects> Objects { get; set; }
        public class QueryTaskDetailHistoryResponseBodyObjects : TeaModel {
            /// <summary>
            /// <para>The time when the task was created. The time format varies based on the site and the Lang parameter: for the Chinese site, the format is yyyy-MM-dd HH:mm:ss and the default time zone of the JVM runtime is used; for the international site, if Lang is set to zh, the format is yyyy-MM-dd HH:mm:ss (UTC), and if Lang is set to en or other values, the format is MMM dd, yyyy HH:mm:ss (UTC).</para>
            /// 
            /// <b>Example:</b>
            /// <para>2019-07-30 00:00:00</para>
            /// </summary>
            [NameInMap("CreateTime")]
            [Validation(Required=false)]
            public string CreateTime { get; set; }

            /// <summary>
            /// <para>The domain name.</para>
            /// 
            /// <b>Example:</b>
            /// <para>example.com</para>
            /// </summary>
            [NameInMap("DomainName")]
            [Validation(Required=false)]
            public string DomainName { get; set; }

            /// <summary>
            /// <para>The execution result of the task.</para>
            /// 
            /// <b>Example:</b>
            /// <para>The domain name has an update prohibition lock</para>
            /// </summary>
            [NameInMap("ErrorMsg")]
            [Validation(Required=false)]
            public string ErrorMsg { get; set; }

            /// <summary>
            /// <para>The instance ID of the domain name.</para>
            /// 
            /// <b>Example:</b>
            /// <para>S123456789</para>
            /// </summary>
            [NameInMap("InstanceId")]
            [Validation(Required=false)]
            public string InstanceId { get; set; }

            /// <summary>
            /// <para>The task detail ID.</para>
            /// 
            /// <b>Example:</b>
            /// <para>75addb07-28a3-450e-b5ec-4234</para>
            /// </summary>
            [NameInMap("TaskDetailNo")]
            [Validation(Required=false)]
            public string TaskDetailNo { get; set; }

            /// <summary>
            /// <para>The task ID.</para>
            /// 
            /// <b>Example:</b>
            /// <para>75addb07-28a3-450e-b5ec-test</para>
            /// </summary>
            [NameInMap("TaskNo")]
            [Validation(Required=false)]
            public string TaskNo { get; set; }

            /// <summary>
            /// <para>The task status. Valid values:</para>
            /// <list type="bullet">
            /// <item><description><b>WAITING_EXECUTE</b>: pending execution</description></item>
            /// <item><description><b>EXECUTING</b>: executing</description></item>
            /// <item><description><b>EXECUTE_SUCCESS</b>: succeeded</description></item>
            /// <item><description><b>EXECUTE_FAILURE</b>: failed</description></item>
            /// </list>
            /// 
            /// <b>Example:</b>
            /// <para>EXECUTE_FAILURE</para>
            /// </summary>
            [NameInMap("TaskStatus")]
            [Validation(Required=false)]
            public string TaskStatus { get; set; }

            /// <summary>
            /// <para>The task status code. Valid values:</para>
            /// <list type="bullet">
            /// <item><description><b>0</b>: pending execution</description></item>
            /// <item><description><b>1</b>: executing</description></item>
            /// <item><description><b>2</b>: succeeded</description></item>
            /// <item><description><b>3</b>: failed</description></item>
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
            /// <item><description><b>CHG_HOLDER</b>: modify registrant information</description></item>
            /// <item><description><b>CHG_DNS</b>: modify DNS</description></item>
            /// <item><description><b>SET_WHOIS_PROTECT</b>: Settings for privacy protection</description></item>
            /// <item><description><b>UPDATE_ADMIN_CONTACT</b>: modify admin contact information</description></item>
            /// <item><description><b>UPDATE_BILLING_CONTACT</b>: modify billing contact information</description></item>
            /// <item><description><b>UPDATE_TECH_CONTACT</b>: modify tech contact information</description></item>
            /// <item><description><b>SET_UPDATE_PROHIBITED</b>: Settings for domain name security lock</description></item>
            /// <item><description><b>SET_TRANSFER_PROHIBITED</b>: Settings for the lock to transfer a domain name to another Alibaba Cloud account</description></item>
            /// <item><description><b>ORDER_ACTIVATE</b>: create registration order</description></item>
            /// <item><description><b>ORDER_RENEW</b>: create renewal order</description></item>
            /// <item><description><b>ORDER_REDEEM</b>: create redemption order</description></item>
            /// <item><description><b>CREATE_DNSHOST</b>: create DNS host</description></item>
            /// <item><description><b>UPDATE_DNSHOST</b>: update DNS host</description></item>
            /// <item><description><b>SYNC_DNSHOST</b>: DNS host synchronization</description></item>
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

            /// <summary>
            /// <para>The number of retries for the task detail.</para>
            /// 
            /// <b>Example:</b>
            /// <para>5</para>
            /// </summary>
            [NameInMap("TryCount")]
            [Validation(Required=false)]
            public int? TryCount { get; set; }

            /// <summary>
            /// <para>The time when the task detail was last executed. The time format varies based on the site and the Lang parameter: for the Chinese site, the format is yyyy-MM-dd HH:mm:ss and the default time zone of the JVM runtime is used; for the international site, if Lang is set to zh, the format is yyyy-MM-dd HH:mm:ss (UTC), and if Lang is set to en or other values, the format is MMM dd, yyyy HH:mm:ss (UTC).</para>
            /// 
            /// <b>Example:</b>
            /// <para>2019-07-30 00:00:00</para>
            /// </summary>
            [NameInMap("UpdateTime")]
            [Validation(Required=false)]
            public string UpdateTime { get; set; }

        }

        /// <summary>
        /// <para>The page size.</para>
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
        public QueryTaskDetailHistoryResponseBodyPrePageCursor PrePageCursor { get; set; }
        public class QueryTaskDetailHistoryResponseBodyPrePageCursor : TeaModel {
            /// <summary>
            /// <para>The time when the task was created. The time format varies based on the site and the Lang parameter: for the Chinese site, the format is yyyy-MM-dd HH:mm:ss and the default time zone of the JVM runtime is used; for the international site, if Lang is set to zh, the format is yyyy-MM-dd HH:mm:ss (UTC), and if Lang is set to en or other values, the format is MMM dd, yyyy HH:mm:ss (UTC).</para>
            /// 
            /// <b>Example:</b>
            /// <para>2019-07-30 00:00:00</para>
            /// </summary>
            [NameInMap("CreateTime")]
            [Validation(Required=false)]
            public string CreateTime { get; set; }

            /// <summary>
            /// <para>The domain name.</para>
            /// 
            /// <b>Example:</b>
            /// <para>example.com</para>
            /// </summary>
            [NameInMap("DomainName")]
            [Validation(Required=false)]
            public string DomainName { get; set; }

            /// <summary>
            /// <para>The execution result of the task.</para>
            /// 
            /// <b>Example:</b>
            /// <para>The domain name has an update prohibition lock</para>
            /// </summary>
            [NameInMap("ErrorMsg")]
            [Validation(Required=false)]
            public string ErrorMsg { get; set; }

            /// <summary>
            /// <para>The instance ID of the domain name.</para>
            /// 
            /// <b>Example:</b>
            /// <para>S123456789</para>
            /// </summary>
            [NameInMap("InstanceId")]
            [Validation(Required=false)]
            public string InstanceId { get; set; }

            /// <summary>
            /// <para>The task detail ID.</para>
            /// 
            /// <b>Example:</b>
            /// <para>75addb07-28a3-450e-b5ec-123</para>
            /// </summary>
            [NameInMap("TaskDetailNo")]
            [Validation(Required=false)]
            public string TaskDetailNo { get; set; }

            /// <summary>
            /// <para>The task ID.</para>
            /// 
            /// <b>Example:</b>
            /// <para>75addb07-28a3-450e-b5ec-test</para>
            /// </summary>
            [NameInMap("TaskNo")]
            [Validation(Required=false)]
            public string TaskNo { get; set; }

            /// <summary>
            /// <para>The task status. Valid values:</para>
            /// <list type="bullet">
            /// <item><description><b>WAITING_EXECUTE</b>: pending execution</description></item>
            /// <item><description><b>EXECUTING</b>: executing</description></item>
            /// <item><description><b>EXECUTE_SUCCESS</b>: succeeded</description></item>
            /// <item><description><b>EXECUTE_FAILURE</b>: failed</description></item>
            /// </list>
            /// 
            /// <b>Example:</b>
            /// <para>EXECUTE_FAILURE</para>
            /// </summary>
            [NameInMap("TaskStatus")]
            [Validation(Required=false)]
            public string TaskStatus { get; set; }

            /// <summary>
            /// <para>The task status code. Valid values:</para>
            /// <list type="bullet">
            /// <item><description><b>0</b>: pending execution</description></item>
            /// <item><description><b>1</b>: executing</description></item>
            /// <item><description><b>2</b>: succeeded</description></item>
            /// <item><description><b>3</b>: failed</description></item>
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
            /// <item><description><b>CHG_HOLDER</b>: modify registrant information</description></item>
            /// <item><description><b>CHG_DNS</b>: modify DNS</description></item>
            /// <item><description><b>SET_WHOIS_PROTECT</b>: Settings for privacy protection</description></item>
            /// <item><description><b>UPDATE_ADMIN_CONTACT</b>: modify admin contact information</description></item>
            /// <item><description><b>UPDATE_BILLING_CONTACT</b>: modify billing contact information</description></item>
            /// <item><description><b>UPDATE_TECH_CONTACT</b>: modify tech contact information</description></item>
            /// <item><description><b>SET_UPDATE_PROHIBITED</b>: Settings for domain name security lock</description></item>
            /// <item><description><b>SET_TRANSFER_PROHIBITED</b>: Settings for the lock to transfer a domain name to another Alibaba Cloud account</description></item>
            /// <item><description><b>ORDER_ACTIVATE</b>: create registration order</description></item>
            /// <item><description><b>ORDER_RENEW</b>: create renewal order</description></item>
            /// <item><description><b>ORDER_REDEEM</b>: create redemption order</description></item>
            /// <item><description><b>CREATE_DNSHOST</b>: create DNS host</description></item>
            /// <item><description><b>UPDATE_DNSHOST</b>: update DNS host</description></item>
            /// <item><description><b>SYNC_DNSHOST</b>: DNS host synchronization</description></item>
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

            /// <summary>
            /// <para>The number of retries for the task detail.</para>
            /// 
            /// <b>Example:</b>
            /// <para>5</para>
            /// </summary>
            [NameInMap("TryCount")]
            [Validation(Required=false)]
            public int? TryCount { get; set; }

            /// <summary>
            /// <para>The time when the task detail was last executed. The time format varies based on the site and the Lang parameter: for the Chinese site, the format is yyyy-MM-dd HH:mm:ss and the default time zone of the JVM runtime is used; for the international site, if Lang is set to zh, the format is yyyy-MM-dd HH:mm:ss (UTC), and if Lang is set to en or other values, the format is MMM dd, yyyy HH:mm:ss (UTC).</para>
            /// 
            /// <b>Example:</b>
            /// <para>2019-07-30 00:00:00</para>
            /// </summary>
            [NameInMap("UpdateTime")]
            [Validation(Required=false)]
            public string UpdateTime { get; set; }

        }

        /// <summary>
        /// <para>The unique request ID.</para>
        /// 
        /// <b>Example:</b>
        /// <para>548CAE74-88F8-402F-8C12-97E747389C51</para>
        /// </summary>
        [NameInMap("RequestId")]
        [Validation(Required=false)]
        public string RequestId { get; set; }

    }

}
