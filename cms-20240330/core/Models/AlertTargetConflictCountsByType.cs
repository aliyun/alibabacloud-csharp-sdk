// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Cms20240330.Models
{
    public class AlertTargetConflictCountsByType : TeaModel {
        /// <summary>
        /// <para>ALERT_ROBOT 类型的冲突对象数。</para>
        /// </summary>
        [NameInMap("alertRobot")]
        [Validation(Required=false)]
        public long? AlertRobot { get; set; }

        /// <summary>
        /// <para>CONTACT 类型的冲突对象数。</para>
        /// </summary>
        [NameInMap("contact")]
        [Validation(Required=false)]
        public long? Contact { get; set; }

        /// <summary>
        /// <para>CONTACT_GROUP 类型的冲突对象数。</para>
        /// </summary>
        [NameInMap("contactGroup")]
        [Validation(Required=false)]
        public long? ContactGroup { get; set; }

        /// <summary>
        /// <para>WEBHOOK 类型的冲突对象数。</para>
        /// </summary>
        [NameInMap("webhook")]
        [Validation(Required=false)]
        public long? Webhook { get; set; }

    }

}
