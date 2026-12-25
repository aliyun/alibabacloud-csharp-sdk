// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Cms20240330.Models
{
    public class ListIncidentTimelinesRequest : TeaModel {
        /// <summary>
        /// <para>Filters the timeline by the change type. Valid values:</para>
        /// <list type="bullet">
        /// <item><description>IncidentCreation: Creates an incident.</description></item>
        /// <item><description>EventAssociation: Associates an event.</description></item>
        /// <item><description>IncidentAcknowledgement: Acknowledges an incident.</description></item>
        /// <item><description>IncidentResolution: Resolves an incident.</description></item>
        /// <item><description>IncidentEscalation: Escalates an incident.</description></item>
        /// <item><description>NotificationSuppression: Suppresses notifications.</description></item>
        /// <item><description>IncidentReassignment: Reassigns the handler of an incident.</description></item>
        /// <item><description>NoteCreation: Adds a note.</description></item>
        /// <item><description>SeverityChange: Changes the severity level.</description></item>
        /// <item><description>IncidentReopen: Reopens an incident.</description></item>
        /// <item><description>IncidentClosure: Closes an incident.</description></item>
        /// </list>
        /// 
        /// <b>Example:</b>
        /// <para>NotificationSuppression</para>
        /// </summary>
        [NameInMap("changeType")]
        [Validation(Required=false)]
        public string ChangeType { get; set; }

        /// <summary>
        /// <para>The end time of the query time range. The time is a UNIX timestamp in milliseconds and is inclusive. If you omit this parameter, the current server time is used. The maximum query time span is 30 days.</para>
        /// 
        /// <b>Example:</b>
        /// <para>1784628693000</para>
        /// </summary>
        [NameInMap("endTime")]
        [Validation(Required=false)]
        public long? EndTime { get; set; }

        /// <summary>
        /// <para>The unique UUID of the incident.</para>
        /// 
        /// <b>Example:</b>
        /// <para>incident-uuid-001</para>
        /// </summary>
        [NameInMap("incidentUuid")]
        [Validation(Required=false)]
        public string IncidentUuid { get; set; }

        /// <summary>
        /// <para>The maximum number of results to return.</para>
        /// 
        /// <b>Example:</b>
        /// <para>10</para>
        /// </summary>
        [NameInMap("maxResults")]
        [Validation(Required=false)]
        public int? MaxResults { get; set; }

        /// <summary>
        /// <para>The pagination token. You can omit this parameter when you query the first page. To query the next page, pass the nextToken value from the previous response.</para>
        /// 
        /// <b>Example:</b>
        /// <para>dGltZWxpbmUtcGFnZS1leGFtcGxl</para>
        /// </summary>
        [NameInMap("nextToken")]
        [Validation(Required=false)]
        public string NextToken { get; set; }

        /// <summary>
        /// <para>Filters the timeline by the contact ID of the operator.</para>
        /// 
        /// <b>Example:</b>
        /// <para>contact-123</para>
        /// </summary>
        [NameInMap("operator")]
        [Validation(Required=false)]
        public string Operator { get; set; }

        /// <summary>
        /// <para>The start time of the query time range. The time is a UNIX timestamp in milliseconds and is inclusive. If you omit this parameter, the start time is 30 days before the end time.</para>
        /// 
        /// <b>Example:</b>
        /// <para>1784625093000</para>
        /// </summary>
        [NameInMap("startTime")]
        [Validation(Required=false)]
        public long? StartTime { get; set; }

        /// <summary>
        /// <para>Filters the timeline by the title of the record. Specify the text included in the title.</para>
        /// 
        /// <b>Example:</b>
        /// <para>testLive</para>
        /// </summary>
        [NameInMap("title")]
        [Validation(Required=false)]
        public string Title { get; set; }

        /// <summary>
        /// <para>Filters the timeline by the operation source. A value of sys indicates a system operation, and a value of user indicates a user operation.</para>
        /// 
        /// <b>Example:</b>
        /// <para>sys</para>
        /// </summary>
        [NameInMap("type")]
        [Validation(Required=false)]
        public string Type { get; set; }

        /// <summary>
        /// <para>The workspace ID.</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>default-cms-xxxx-cn-hangzhou</para>
        /// </summary>
        [NameInMap("workspace")]
        [Validation(Required=false)]
        public string Workspace { get; set; }

    }

}
