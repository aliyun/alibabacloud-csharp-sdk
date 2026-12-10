// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Cms20240330.Models
{
    public class AlertTargetConflictCountsByType : TeaModel {
        /// <summary>
        /// <para>The number of conflicting objects of the ALERT_ROBOT type.</para>
        /// 
        /// <b>Example:</b>
        /// <para>1</para>
        /// </summary>
        [NameInMap("alertRobot")]
        [Validation(Required=false)]
        public long? AlertRobot { get; set; }

        /// <summary>
        /// <para>The number of conflicting objects of the CONTACT type.</para>
        /// 
        /// <b>Example:</b>
        /// <para>3</para>
        /// </summary>
        [NameInMap("contact")]
        [Validation(Required=false)]
        public long? Contact { get; set; }

        /// <summary>
        /// <para>The number of conflicting objects of the CONTACT_GROUP type.</para>
        /// 
        /// <b>Example:</b>
        /// <para>2</para>
        /// </summary>
        [NameInMap("contactGroup")]
        [Validation(Required=false)]
        public long? ContactGroup { get; set; }

        /// <summary>
        /// <para>The number of conflicting objects of the WEBHOOK type.</para>
        /// 
        /// <b>Example:</b>
        /// <para>4</para>
        /// </summary>
        [NameInMap("webhook")]
        [Validation(Required=false)]
        public long? Webhook { get; set; }

    }

}
