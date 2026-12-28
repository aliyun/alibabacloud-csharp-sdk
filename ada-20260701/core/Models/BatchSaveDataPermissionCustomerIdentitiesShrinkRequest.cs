// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Ada20260701.Models
{
    public class BatchSaveDataPermissionCustomerIdentitiesShrinkRequest : TeaModel {
        /// <summary>
        /// <para>The identity mapping list. This parameter is required and must be a JSON array containing 1 to 500 items. Each item includes principal_type, principal_id, and customer_user_id. An empty string for customer_user_id indicates that the binding is cleared.</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>[{&quot;EmployeeId&quot;:&quot;084102&quot;,&quot;CustomerUserId&quot;:&quot;emp_001&quot;},{&quot;Email&quot;:&quot;<a href="mailto:lisi@example.com">lisi@example.com</a>&quot;,&quot;CustomerUserId&quot;:&quot;emp_002&quot;}]</para>
        /// </summary>
        [NameInMap("Bindings")]
        [Validation(Required=false)]
        public string BindingsShrink { get; set; }

        /// <summary>
        /// <para>The connector ID. Specify either this parameter or IntegrationId.</para>
        /// 
        /// <b>Example:</b>
        /// <para>conn_01j8example001</para>
        /// </summary>
        [NameInMap("ConnectorId")]
        [Validation(Required=false)]
        public string ConnectorId { get; set; }

        /// <summary>
        /// <para>The permission integration ID. Specify either this parameter or ConnectorId.</para>
        /// 
        /// <b>Example:</b>
        /// <para>dpint_01j8example001</para>
        /// </summary>
        [NameInMap("IntegrationId")]
        [Validation(Required=false)]
        public string IntegrationId { get; set; }

        /// <summary>
        /// <para>The business identity system ID. This parameter is optional. If omitted, the default business identity system of the current database is used.</para>
        /// 
        /// <b>Example:</b>
        /// <para>dpus_01j8example001</para>
        /// </summary>
        [NameInMap("UserSourceId")]
        [Validation(Required=false)]
        public string UserSourceId { get; set; }

    }

}
